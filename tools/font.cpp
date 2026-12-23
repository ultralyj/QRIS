// Build a compact glyph texture from the characters used by the game.
// This is a build tool. It is not linked to either player.
#include <cstdio>
#include <cstdlib>
#include <vector>
#include <ft2build.h>
#include FT_FREETYPE_H
#include FT_MULTIPLE_MASTERS_H
#include <png.h>
int main(int argc,char**argv) {
    if (argc!=4) return 1;
    FT_Library lib;
    FT_Face face;
    if(FT_Init_FreeType(&lib) || FT_New_Face(lib,argv[1],0,&face)) return 2;
    FT_Fixed weight=500*65536;
    FT_Set_Var_Design_Coordinates(face,1,&weight);
    constexpr int width=2048, height=4096, size=76;
    FT_Set_Pixel_Sizes(face,0,size);
    std::vector<unsigned char> px(width*height,0);
    int x=3,y=3,line=0,total=0;
    FILE* table=fopen(argv[3],"w");
    fprintf(table,"atlas %d %d %d\n",width,height,size);
    int cp;
    while(scanf("%d",&cp)==1) {
        if(!FT_Get_Char_Index(face,cp)) { fprintf(stderr,"Missing character U+%04x\n",cp); continue; }
        if(FT_Load_Char(face,cp,FT_LOAD_RENDER|FT_LOAD_NO_HINTING)) return 3;
        auto g=face->glyph;
        int w=g->bitmap.width,h=g->bitmap.rows;
        if(x+w+6>=width) { x=3; y+=line+6; line=0; }
        if(y+h+6>=height) return 4;
        for(int j=0;j<h;j++) for(int i=0;i<w;i++)
            px[(y+j)*width+x+i]=g->bitmap.buffer[g->bitmap.pitch*j+i];
        int base=cp<128?28:29;
        fprintf(table,"%d %d %d %d %d %d %d %ld\n",cp,x-2,y-2,w+4,h+4,
                g->bitmap_left-2,base-g->bitmap_top-2,g->advance.x);
        line=std::max(line,h); x+=w+6;total++;
    }
    fclose(table);
    png_image image{};
    image.width=width;image.height=height;image.version=PNG_IMAGE_VERSION;image.format=PNG_FORMAT_GRAY;
    if(!png_image_write_to_file(&image,argv[2],0,px.data(),0,nullptr)) return 5;
    printf("%d glyphs · %d / %d lines\n",total,y+line,height);
}
