from reportlab.pdfgen import canvas
from reportlab.lib.pagesizes import A4
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
import pypdfium2 as pdfium
from pathlib import Path
for k,f in [('M','malgun'),('B','malgunbd')]:
    pdfmetrics.registerFont(TTFont(k,f'C:/Windows/Fonts/{f}.ttf'))
out='성평등 인포그래픽.pdf'
c=canvas.Canvas(out,pagesize=A4)
c.setTitle('온라인 댓글 속 성별 관련 혐오 표현')
def box(x,y,w,h,col):
    c.setFillColor(col)
    c.rect(x,842-y-h,w,h,fill=1,stroke=0)
def txt(x,y,s,n=10,col='#23304A',bold=False):
    c.setFillColor(col)
    c.setFont('B' if bold else 'M',n)
    c.drawString(x,842-y,s)
def head(y,s):
    txt(32,y,s,14,'#5844A7',True)
box(0,0,596,134,'#211A46')
txt(32,31,'빅데이터 활용하기  /  SDG 5 성평등',11,'#DACFFF',True)
txt(32,70,'온라인 댓글 속 성별 관련 혐오 표현',25,'#FFFFFF',True)
txt(32,103,'한국어 혐오 표현 데이터셋 UnSmile의 댓글 18,741개 분석',12,'#EEE8FF')
head(160,'1  문제 제기')
txt(32,180,'한국어 온라인 댓글 표본에서 성별 관련 혐오 표현은 얼마나 자주 나타날까?',11)
for x,num,lab in [(32,'18,741개','전처리 후 분석 댓글'),(212,'1,993건','여성/가족 라벨 · 10.6%'),(392,'1,681건','남성 라벨 · 9.0%')]:
    box(x,195,171,62,'#F1ECFF')
    txt(x+12,222,num,20,'#5844A7',True)
    txt(x+12,243,lab,10)
head(283,'2  데이터 수집 및 전처리')
txt(32,303,'UnSmile의 학습·검증 데이터 18,742행을 합친 뒤 문장 결측값과 중복을 제거했다.')
head(335,'3  혐오 유형별 댓글 수')
data=[('악플/욕설',3929),('인종/국적',2154),('여성/가족',1993),('남성',1681),('종교',1471),('성소수자',1421),('지역',1312),('연령',749),('기타 혐오',703)]
for i,(lab,n) in enumerate(data):
    y=345+i*15
    hi=i in (2,3)
    w=n/3929*347
    txt(32,y+10,lab,10,bold=hi)
    box(112,y,w,12,'#694BD2' if hi else '#A6B2C7')
    txt(119+w,y+10,f'{n:,}',10,bold=hi)
txt(32,490,'한 댓글에 여러 라벨이 붙을 수 있어 유형별 건수와 비율을 단순 합산할 수 없다.',9)
head(515,'4  해석 및 제안')
txt(32,534,'여성/가족과 남성은 9개 유형 중 각각 3위와 4위였다. 이 결과는 UnSmile 표본의')
txt(32,550,'특성을 보여 주며, 전체 온라인 댓글이나 일상 대화의 빈도로 일반화하기 어렵다.')
for x,title,body in [(32,'01  성평등 캠페인','차별적 표현을 알아보고 대체 표현을 연습한다.'),(302,'02  성평등 포스터','학교나 지역 게시판에 존중하는 표현을 소개한다.')]:
    box(x,562,260,49,'#F1ECFF')
    txt(x+10,581,title,11,'#5844A7',True)
    txt(x+10,598,body,9)
head(634,'5  주요 분석 코드')
box(32,645,530,140,'#F1F3F7')
code = [
    'import pandas as pd',
    'import matplotlib.pyplot as plt',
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
    'plt.ylabel("댓글 수")',
    'plt.show()',
]
for i, line in enumerate(code):
    txt(43,657+i*9.6,line,8.5)
txt(32,800,'출처  Hugging Face UnSmile · 팀 Colab 실행 결과 · 성평등 발표 자료',9)
txt(32,819,'김진수 · 김성민 · 이현민',10,'#5844A7',True)
c.showPage()
c.save()
d=pdfium.PdfDocument(out)
assert len(d)==1
d[0].render(scale=1.15).to_pil().save('infographic-preview.png')
sample=pdfium.PdfDocument(str(next((Path.home()/'Downloads').glob('*샘플*인포그래픽.pdf'))))
sample[0].render(scale=.65).to_pil().save('sample-preview.png')
