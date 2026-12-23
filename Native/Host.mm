#import <Cocoa/Cocoa.h>
#import <Metal/Metal.h>
#import <MetalKit/MetalKit.h>
#import <QuartzCore/CAMetalLayer.h>
#import <GameController/GameController.h>
#import <AVFoundation/AVFoundation.h>
#include <algorithm>
#include <cmath>
#include <vector>

using std::max;
using std::min;
#define API extern "C" __attribute__((visibility("default")))
struct Batch { int image, start, count; };
struct Keys { int held, tap, active, pad, pointer; float x, y; };
static id<MTLDevice> gpu;
static id<MTLCommandQueue> queue;
static id<MTLRenderPipelineState> brushPSO, pagePSO;
static id<MTLTexture> grain, textures[256], raw, flat, finalImage;
static id<MTLBuffer> vb[3], ib[3];
static dispatch_semaphore_t frames;
static int width=0, height=0, frame=0, msaa=4;
static bool offline, closing=false;
static CAMetalLayer *layer;
static NSWindow *window;
static NSView *view;
static Keys input={0,0,1,0,0,0,0};
static NSString *resources;
static NSMutableDictionary<NSString*,NSData*>* effects;
static NSMutableArray<AVAudioPlayer*>* voices;

@interface QRWindow : NSWindow<NSWindowDelegate>
@end
@implementation QRWindow
-(BOOL)canBecomeKeyWindow {return YES;}
-(void)windowWillClose:(NSNotification*)n {closing=true;}
-(void)windowDidResignKey:(NSNotification*)n {input.held=0;input.tap=0;input.active=0;}
-(void)windowDidBecomeKey:(NSNotification*)n {input.active=1;}
-(BOOL)acceptsFirstResponder {return YES;}
-(void)keyDown:(NSEvent*)event {}
-(void)keyUp:(NSEvent*)event {}
@end

@interface QRAppDelegate : NSObject<NSApplicationDelegate>
@end
@implementation QRAppDelegate
-(NSApplicationTerminateReply)applicationShouldTerminate:(NSApplication*)app {
    closing=true; return NSTerminateCancel;
}
@end
static QRAppDelegate *appDelegate;

static void addItem(NSMenu* menu,NSString* label,SEL action,NSString* shortcut) {
    [menu addItemWithTitle:label action:action keyEquivalent:shortcut];
}
static void startWindow() {
    [NSApplication sharedApplication];
    appDelegate = [QRAppDelegate new];
    NSApp.delegate=appDelegate;
    [NSApp setActivationPolicy:NSApplicationActivationPolicyRegular];
    NSMenu* bar=[NSMenu new];
    NSMenuItem* item=[NSMenuItem new];
    [bar addItem:item];
    NSMenu* app=[NSMenu new];
    addItem(app,@"关于 QRIS",@selector(orderFrontStandardAboutPanel:),@"");
    [app addItem:NSMenuItem.separatorItem];
    addItem(app,@"隐藏 QRIS",@selector(hide:),@"h");
    addItem(app,@"退出 QRIS",@selector(terminate:),@"q");
    item.submenu=app;
    item=[NSMenuItem new];[bar addItem:item];
    NSMenu* win=[[NSMenu alloc] initWithTitle:@"窗口"];
    addItem(win,@"最小化",@selector(performMiniaturize:),@"m");
    addItem(win,@"关闭",@selector(performClose:),@"w");
    addItem(win,@"切换全屏",@selector(toggleFullScreen:),@"");
    item.submenu=win;NSApp.mainMenu=bar;
    [NSApp finishLaunching];
    NSRect screen=NSScreen.mainScreen.visibleFrame;
    CGFloat w=round(min(1600.,min(screen.size.width*.92,(screen.size.height-42)*1.62)));
    NSUInteger style=NSWindowStyleMaskTitled|NSWindowStyleMaskClosable|NSWindowStyleMaskMiniaturizable|NSWindowStyleMaskResizable|NSWindowStyleMaskFullSizeContentView;
    QRWindow* q=[[QRWindow alloc] initWithContentRect:NSMakeRect(0,0,w,w*9/16)
        styleMask:style backing:NSBackingStoreBuffered defer:NO];
    window=q; q.delegate=q; q.title=@"QRIS";
    q.titlebarAppearsTransparent=YES;
    q.titleVisibility=NSWindowTitleHidden;
    q.releasedWhenClosed=NO;
    q.backgroundColor=[NSColor colorWithRed:.05 green:.09 blue:.12 alpha:1];
    q.acceptsMouseMovedEvents=YES;
    q.collectionBehavior=NSWindowCollectionBehaviorFullScreenPrimary;
    q.contentAspectRatio=NSMakeSize(16,9); q.contentMinSize=NSMakeSize(640,360);
    [q center];
    view=q.contentView;view.wantsLayer=YES;
    view.layer.backgroundColor=q.backgroundColor.CGColor;
    layer=[CAMetalLayer layer];
    layer.device=gpu;layer.pixelFormat=MTLPixelFormatBGRA8Unorm;
    layer.displaySyncEnabled=YES;layer.opaque=YES;
    layer.maximumDrawableCount=3;layer.allowsNextDrawableTimeout=YES;
    [view.layer addSublayer:layer];
    [q makeKeyAndOrderFront:nil];
    [NSApp activateIgnoringOtherApps:YES];
}

static id<MTLRenderPipelineState> pipeline(id<MTLLibrary> lib,NSString* name,bool blend) {
    MTLRenderPipelineDescriptor* desc=[MTLRenderPipelineDescriptor new];
    desc.vertexFunction=[lib newFunctionWithName:[name stringByAppendingString:@"_vertex"]];
    desc.fragmentFunction=[lib newFunctionWithName:[name stringByAppendingString:@"_fragment"]];
    desc.rasterSampleCount=blend?msaa:1;
    auto a=desc.colorAttachments[0];
    a.pixelFormat=MTLPixelFormatBGRA8Unorm;
    if(blend) {
        a.blendingEnabled=YES;
        a.sourceRGBBlendFactor=MTLBlendFactorSourceAlpha;
        a.sourceAlphaBlendFactor=MTLBlendFactorOne;
        a.destinationRGBBlendFactor=MTLBlendFactorOneMinusSourceAlpha;
        a.destinationAlphaBlendFactor=MTLBlendFactorOneMinusSourceAlpha;
    }
    NSError* err=nil;
    auto result=[gpu newRenderPipelineStateWithDescriptor:desc error:&err];
    if (!result) NSLog(@"QRIS pipeline: %@",err);
    return result;
}

static id<MTLTexture> target(bool multisample,bool readable) {
    auto d=[MTLTextureDescriptor texture2DDescriptorWithPixelFormat:MTLPixelFormatBGRA8Unorm
        width:width height:height mipmapped:NO];
    d.usage=MTLTextureUsageRenderTarget|MTLTextureUsageShaderRead;
    d.storageMode=readable?MTLStorageModeShared:MTLStorageModePrivate;
    if(multisample) { d.textureType=MTLTextureType2DMultisample;d.sampleCount=msaa; }
    return [gpu newTextureWithDescriptor:d];
}

static void sizeTargets(int w,int h) {
    if(width==w && height==h) return;
    width=w;height=h;
    raw=target(true,false);flat=target(false,false);
    if(offline) finalImage=target(false,true);
    else layer.drawableSize=CGSizeMake(w,h);
}

API int qr_start(const char* base,const uint8_t* noise,int offW,int offH) {
    @autoreleasepool {
        offline=offW>0;
        resources=[NSString stringWithUTF8String:base];
        gpu=MTLCreateSystemDefaultDevice();
        if(!gpu) {NSLog(@"QRIS needs a Metal device.");return 0;}
        msaa=[gpu supportsTextureSampleCount:4]?4:2;
        queue=[gpu newCommandQueue];
        frames=dispatch_semaphore_create(3);
        NSError* err=nil;
        NSString* file=[resources stringByAppendingPathComponent:@"Paper.metal"];
        NSString* source=[NSString stringWithContentsOfFile:file encoding:NSUTF8StringEncoding error:&err];
        if(!source) {NSLog(@"QRIS shader: %@",err);return 0;}
        auto lib=[gpu newLibraryWithSource:source options:nil error:&err];
        if(!lib) {NSLog(@"QRIS shader: %@",err);return 0;}
        brushPSO=pipeline(lib,@"ink",true);pagePSO=pipeline(lib,@"page",false);
        if(!brushPSO||!pagePSO) return 0;
        auto d=[MTLTextureDescriptor texture2DDescriptorWithPixelFormat:MTLPixelFormatRGBA8Unorm width:512 height:512 mipmapped:NO];
        d.storageMode=MTLStorageModeShared;d.usage=MTLTextureUsageShaderRead;
        grain=[gpu newTextureWithDescriptor:d];
        [grain replaceRegion:MTLRegionMake2D(0,0,512,512) mipmapLevel:0 withBytes:noise bytesPerRow:2048];
        if(offline) sizeTargets(offW,offH); else {
            voices=[NSMutableArray new];effects=[NSMutableDictionary new];
            startWindow();
        }
        return 1;
    }
}

API int qr_texture(int n,const char* name) {
    if(n<0 || n>=256) return 0;
    @autoreleasepool {
        NSString* path=[resources stringByAppendingPathComponent:
            [NSString stringWithFormat:@"Paintings/%s.png",name]];
        NSError* err=nil;
        MTKTextureLoader* loader=[[MTKTextureLoader alloc] initWithDevice:gpu];
        textures[n]=[loader newTextureWithContentsOfURL:[NSURL fileURLWithPath:path]
            options:@{MTKTextureLoaderOptionSRGB:@NO,MTKTextureLoaderOptionGenerateMipmaps:@YES,
                      MTKTextureLoaderOptionTextureStorageMode:@(MTLStorageModePrivate)}
            error:&err];
        if(!textures[n]) { NSLog(@"QRIS could not load %@ · %@",path,err);return 0; }
        return 1;
    }
}

static void upload(id<MTLBuffer> __strong& buffer, const void* bytes,NSUInteger size) {
    if(!buffer||buffer.length<size) buffer=[gpu newBufferWithLength:(size+65535)&~65535ul
        options:MTLResourceStorageModeShared|MTLResourceCPUCacheModeWriteCombined];
    memcpy(buffer.contents,bytes,size);
}

static void saveFrame(const char *path) {
    int row=width*4;
    std::vector<uint8_t> p(row*height);
    [finalImage getBytes:p.data() bytesPerRow:row fromRegion:MTLRegionMake2D(0,0,width,height) mipmapLevel:0];
    if(!strcmp(path,"-")) { fwrite(p.data(),1,p.size(),stdout);return; }
    CGColorSpaceRef cs=CGColorSpaceCreateWithName(kCGColorSpaceSRGB);
    CGContextRef c=CGBitmapContextCreate(p.data(),width,height,8,row,cs,kCGBitmapByteOrder32Little|kCGImageAlphaPremultipliedFirst);
    CGImageRef image=CGBitmapContextCreateImage(c);
    NSURL* url=[NSURL fileURLWithPath:[NSString stringWithUTF8String:path]];
    CGImageDestinationRef dest=CGImageDestinationCreateWithURL((__bridge CFURLRef)url,CFSTR("public.png"),1,nil);
    if(dest) {
        CGImageDestinationAddImage(dest,image,nil);
        CGImageDestinationFinalize(dest);
        CFRelease(dest);
    }
    CGImageRelease(image);CGContextRelease(c);CGColorSpaceRelease(cs);
}

API void qr_draw(const void* pts,int pc,const void* ids,int ic,const Batch* batches,int count,
                 const float* params,const char *save) {
    @autoreleasepool {
        id<CAMetalDrawable> drawable=nil;
        if(!offline) {
            NSSize v=view.bounds.size;
            if(v.width<2||v.height<2||window.miniaturized) return;
            double scale=min(v.width/1600.,v.height/900.);
            CGFloat w=1600*scale,h=900*scale;
            CGRect frame=CGRectMake((v.width-w)/2,(v.height-h)/2,w,h);
            if(!CGRectEqualToRect(layer.frame,frame)) {
                [CATransaction begin];[CATransaction setDisableActions:YES];
                layer.frame=frame;
                [CATransaction commit];
            }
            int samples=(int)max(40.,min(192.,round(w*window.backingScaleFactor/16)));
            sizeTargets(samples*16,samples*9);
            if(save)finalImage=target(false,true);
            else {drawable=[layer nextDrawable]; if(!drawable) return;}
        }
        dispatch_semaphore_wait(frames,DISPATCH_TIME_FOREVER);
        frame=(frame+1)%3;
        upload(vb[frame],pts,pc*20);upload(ib[frame],ids,ic*4);
        id<MTLCommandBuffer> buf=[queue commandBuffer];
        auto pass=[MTLRenderPassDescriptor renderPassDescriptor];
        auto p=pass.colorAttachments[0];p.texture=raw;p.resolveTexture=flat;
        p.loadAction=MTLLoadActionClear;p.clearColor=MTLClearColorMake(.96,.94,.90,1);
        p.storeAction=MTLStoreActionMultisampleResolve;
        auto e=[buf renderCommandEncoderWithDescriptor:pass];
        [e setRenderPipelineState:brushPSO];[e setVertexBuffer:vb[frame] offset:0 atIndex:0];
        [e setFragmentTexture:grain atIndex:1];
        for(int j=0;j<count;j++) {
            const auto& b=batches[j];
            if(!b.count)continue;
            [e setFragmentTexture:textures[b.image] atIndex:0];
            [e drawIndexedPrimitives:MTLPrimitiveTypeTriangle indexCount:b.count indexType:MTLIndexTypeUInt32
                indexBuffer:ib[frame] indexBufferOffset:b.start*4];
        }
        [e endEncoding];
        pass=[MTLRenderPassDescriptor renderPassDescriptor];
        p=pass.colorAttachments[0];p.texture=offline||save?finalImage:drawable.texture;
        p.loadAction=MTLLoadActionDontCare;p.storeAction=MTLStoreActionStore;
        e=[buf renderCommandEncoderWithDescriptor:pass];
        [e setRenderPipelineState:pagePSO];[e setFragmentTexture:flat atIndex:0];
        [e setFragmentTexture:grain atIndex:1];[e setFragmentBytes:params length:64 atIndex:0];
        [e drawPrimitives:MTLPrimitiveTypeTriangle vertexStart:0 vertexCount:3];
        [e endEncoding];
        if(drawable) [buf presentDrawable:drawable];
        [buf addCompletedHandler:^(id<MTLCommandBuffer> b) {
            if(b.error) NSLog(@"QRIS frame error: %@",b.error);
            dispatch_semaphore_signal(frames);
        }];
        [buf commit];
        if(save) { [buf waitUntilCompleted];saveFrame(save);if(!offline)finalImage=nil; }
    }
}

static int binding(int scan) {
    switch(scan) {
        case 0: case 123:return 1; // A, arrow
        case 2: case 124:return 2;
        case 13: case 126:return 4;
        case 1: case 125:return 8;
        case 49: case 6: return 16; // space, Z
        case 14: case 7: return 32; // E, X
        case 8: case 56: case 60: return 64; // C, Shift
        case 36: case 76:return 128;
        case 53:return 256;
        case 48: case 38:return 512;
        case 46:return 1024;
        case 3: case 103:return 2048;
        case 15:return 8192;
        case 33:return 16384;case 30:return 32768;
        case 35:return 65536;
        case 12:return 131072;
        default:return 0;
    }
}
static int padState() {
    GCExtendedGamepad* p=GCController.current.extendedGamepad;
    if(!p) for(GCController* c in GCController.controllers) {
        if(c.extendedGamepad) {p=c.extendedGamepad;break;}
    }
    if(!p) return 0;
    int v=0;
    if(p.dpad.left.pressed||p.leftThumbstick.xAxis.value<-.32)v|=1;
    if(p.dpad.right.pressed||p.leftThumbstick.xAxis.value>.32)v|=2;
    if(p.dpad.up.pressed||p.leftThumbstick.yAxis.value>.44)v|=4;
    if(p.dpad.down.pressed||p.leftThumbstick.yAxis.value<-.44)v|=8;
    if(p.buttonA.pressed)v|=16;
    if(p.buttonX.pressed)v|=32;
    if(p.rightTrigger.pressed||p.buttonB.pressed)v|=64;
    if(p.buttonMenu.pressed)v|=65536;
    if(p.buttonOptions.pressed)v|=8192;
    if(p.rightThumbstickButton.pressed)v|=131072;
    if(p.buttonY.pressed)v|=512;
    if(p.leftShoulder.pressed)v|=16384;
    if(p.rightShoulder.pressed)v|=32768;
    return v;
}

API int qr_poll(Keys* state) {
    @autoreleasepool {
        static int lastPad=0;
        NSEvent* event;
        while((event=[NSApp nextEventMatchingMask:NSEventMaskAny untilDate:NSDate.distantPast
                     inMode:NSDefaultRunLoopMode dequeue:YES])) {
            switch(event.type) {
                case NSEventTypeKeyDown: case NSEventTypeKeyUp: case NSEventTypeFlagsChanged: {
                    int key=binding(event.keyCode);
                    if(!key) break;
                    bool down=event.type==NSEventTypeFlagsChanged?(event.modifierFlags&NSEventModifierFlagShift)!=0:
                               event.type==NSEventTypeKeyDown;
                    if(down && !(event.modifierFlags&NSEventModifierFlagCommand)) {
                        if(!(input.held&key)) input.tap|=key;
                        input.held|=key;input.pad=0;[NSCursor setHiddenUntilMouseMoves:YES];
                    } else input.held&=~key;
                    break;
                }
                case NSEventTypeLeftMouseDown:input.tap|=4096;input.held|=4096;
                    input.pointer=1;input.pad=0;break;
                case NSEventTypeLeftMouseUp:input.held&=~4096;break;
                case NSEventTypeMouseMoved:case NSEventTypeLeftMouseDragged:
                    input.pointer=1;input.pad=0;break;
                default:break;
            }
            [NSApp sendEvent:event];
        }
        [NSApp updateWindows];
        NSPoint mouse=[view convertPoint:window.mouseLocationOutsideOfEventStream fromView:nil];
        NSRect rect=layer.frame;
        if(rect.size.width>0) {
            input.x=(mouse.x-rect.origin.x)*1600/rect.size.width;
            input.y=900-(mouse.y-rect.origin.y)*900/rect.size.height;
        }
        *state=input;input.tap=0;input.pointer=0;
        int pad=padState();
        if((pad&~lastPad)!=0) {input.pad=1;state->pad=1;[NSCursor setHiddenUntilMouseMoves:YES];}
        state->held|=pad;state->tap|=pad&~lastPad;lastPad=pad;
        if(!NSApp.active||!window.keyWindow||window.miniaturized) state->active=0;
        if(!state->active) {state->held=0;state->tap=0;input.held=0;}
        return !closing;
    }
}
API void qr_fullscreen() { @autoreleasepool { [window toggleFullScreen:nil]; } }
API void qr_close() { @autoreleasepool { [window orderOut:nil]; } }

// Keep two independent streams during a chapter transition. A music gain
// tweak acts on both streams and does not reset the play head.
struct Stream {
    AVAudioPlayer* player;
    float amount, goal, velocity;
    void target(float gain,float duration) {
        goal=gain;velocity=fabsf(goal-amount)/max(.001f,duration);
    }
};
static Stream tracks[2];
static int current=0;
static float musicLevel=1,fxLevel=1;
static bool suspended=false;
static NSURL* soundURL(const char *name,NSString* ext) {
    NSString* file=[resources stringByAppendingPathComponent:
        [NSString stringWithFormat:@"Sounds/%s.%@",name,ext]];
    return [NSURL fileURLWithPath:file];
}
API void qr_music(const char* name,float gain,float seconds,int loop) {
    @autoreleasepool {
        if(offline)return;
        tracks[current].target(0,seconds);
        current=1-current;
        auto& t=tracks[current];
        [t.player stop];t.player=nil;t.amount=0;
        if(!name||!*name) return;
        NSError* err=nil;
        t.player=[[AVAudioPlayer alloc] initWithContentsOfURL:soundURL(name,@"mp3") error:&err];
        if(!t.player){NSLog(@"QRIS music: %@",err);return;}
        t.player.numberOfLoops=loop?-1:0;t.player.volume=0;
        t.target(gain,seconds);[t.player prepareToPlay];
        if(!suspended)[t.player play];
    }
}
API void qr_sound(const char *name,float gain,float pan,float pitch) {
    @autoreleasepool {
        if(offline||suspended||gain*fxLevel<.002)return;
        NSString* key=[NSString stringWithUTF8String:name];
        NSData* data=effects[key];
        if(!data) {
            data=[NSData dataWithContentsOfURL:soundURL(name,@"wav")]; if(!data)return;
            effects[key]=data;
        }
        if(voices.count>=24) { [voices[0] stop];[voices removeObjectAtIndex:0]; }
        AVAudioPlayer* v=[[AVAudioPlayer alloc] initWithData:data error:nil];
        v.enableRate=YES;v.rate=pitch;v.volume=gain*fxLevel;v.pan=pan;
        if([v play]) [voices addObject:v];
    }
}
API void qr_mix(float a,float b) {
    @autoreleasepool {
        musicLevel=a;fxLevel=b;
        if(b==0) for(AVAudioPlayer* v in voices)[v stop];
    }
}
API void qr_audio(float dt,int pause) {
    @autoreleasepool {
        for(auto& t:tracks) {
            if(!t.player)continue;
            if(pause!=suspended) {
                if(pause) [t.player pause];
                else [t.player play];
            }
            if(pause)continue;
            if(t.amount<t.goal)t.amount=min(t.goal,t.amount+dt*t.velocity);
            else t.amount=max(t.goal,t.amount-dt*t.velocity);
            t.player.volume=musicLevel*t.amount;
            if(t.amount<=0&&t.goal<=0){[t.player stop];t.player=nil;}
        }
        for(NSInteger j=voices.count-1;j>=0;--j) {
            AVAudioPlayer* v=voices[j];
            if(pause)[v stop];
            if(!v.playing) [voices removeObjectAtIndex:j];
        }
        suspended=pause;
    }
}
