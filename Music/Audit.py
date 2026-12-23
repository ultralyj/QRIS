"""Verify chapter loops and the exported soundtrack against the cue sheet."""
import json
from Render import HERE,TMP, SOUNDS, CUES, meter

if __name__=='__main__':
    rows=['# QRIS 配乐检查','',
          '每首曲子独立混音。原始母带与游戏导入文件都以 48 kHz 双声道制作。下表以母带 / 游戏导入文件列出两次测量。Unity 播放时还会叠加脚步、回声和随场景变化的环境音。',
          '', '| 曲名 | 长度（秒） | 响度（LUFS） | 动态范围（LU） | 真峰值（dBTP） |',
          '|---|---:|---:|---:|---:|']
    for cue in CUES:
        n=cue['id']
        files=[TMP/(n+'.wav'),SOUNDS/(n+'.mp3')]
        m=[meter(file) for file in files]
        for data in m:
            assert data['sample_rate']==48000 and data['channels']==2
            assert abs(data['duration']-cue['seconds'])<.1
            assert -15.5<=data['I']<=-13.5 and data['TP']<=-1.0 and 7<=data['LRA']<=12,(n,data)
        row=[cue['title'],str(round(cue['seconds'],2))]+[' / '.join(str(data[k]) for data in m) for k in ('I','LRA','TP')]
        rows.append('| '+' | '.join(row)+' |')
        print(rows[-1])
    (HERE.parent/'docs/score-audit.md').write_text('\n'.join(rows)+'\n')
