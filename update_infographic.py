from pathlib import Path
p=Path('make_infographic.py')
s=p.read_text(encoding='utf-8-sig')
start=s.index("head(697")
end=s.index("txt(32,800",start)
s=s[:start]+'''head(634,'5  주요 분석 코드')
box(32,645,530,140,'#F1F3F7')
code = [
    'import pandas as pd; import matplotlib.pyplot as plt',
    'from datasets import load_dataset',
    'raw = load_dataset("smilegate-ai/kor_unsmile")  # 학습·검증 데이터 수집',
    'df = pd.concat([raw["train"].to_pandas(), raw["valid"].to_pandas()])',
    'df = df.dropna(subset=["문장"]).drop_duplicates(subset=["문장"])  # 전처리',
    'labels = ["여성/가족", "남성", "성소수자", "인종/국적", "연령",',
    '          "지역", "종교", "기타 혐오", "악플/욕설"]',
    'counts = df[labels].sum().sort_values(ascending=False)  # 유형별 집계',
    'colors = ["red" if label in ["여성/가족", "남성"] else "gray"',
    '          for label in counts.index]',
    'plt.bar(counts.index, counts.values, color=colors)  # 막대그래프',
    'plt.ylabel("댓글 수"); plt.xticks(rotation=30); plt.tight_layout(); plt.show()',
]
for i, line in enumerate(code):
    txt(43,657+i*10.9,line,8.5)
'''+s[end:]
s=s.replace('y=350+i*19','y=345+i*15').replace('32,533','32,490').replace("head(562","head(515").replace('32,583','32,534').replace('32,600','32,550').replace('x,615,260,56','x,562,260,49').replace('x+10,637','x+10,581').replace('x+10,655','x+10,598')
s=s.replace("'import pandas as pd; import matplotlib.pyplot as plt',","'import pandas as pd',\n    'import matplotlib.pyplot as plt',").replace("'plt.ylabel(\"댓글 수\"); plt.xticks(rotation=30); plt.tight_layout(); plt.show()',","'plt.ylabel(\"댓글 수\")',\n    'plt.show()',").replace('i*10.9','i*9.6')
p.write_text(s,encoding='utf-8')
