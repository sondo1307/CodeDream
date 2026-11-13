import json,random,subprocess,os,sys
D=os.path.dirname(os.path.abspath(__file__))+'/..'
MA=os.path.splitext(os.path.basename(__file__))[0]
random.seed(sum(map(ord,MA)))
def run(i):
    return subprocess.run(['python3',D+'/loigiai/'+MA+'.py'],input=i,capture_output=True,text=True).stdout
def arr(a): return ' '.join(map(str,a))
tests=[]
def T(i): tests.append(i)
R=random.randint

def H(rows): T('%d\n'%len(rows)+''.join('%d %d\n'%r for r in rows))
H([(0,0)]);H([(0,1)]);H([(0,2)]);H([(100,100)]);H([(0,100)]);H([(98,100),(99,100),(100,100)]);H([(5,6),(5,7),(5,5)])
for k in range(5):
    n=R(1,10);rows=[]
    for _ in range(n):
        b=R(0,8);rows.append((R(0,b),b))
    H(rows)
rows=[];
for _ in range(100):
    b=R(0,100);rows.append((R(max(0,b-3),b),b))
H(rows)
rows=[]
for _ in range(100):
    b=R(0,100);rows.append((R(0,b),b))
H(rows)
H([(0,100)]*100)

while len(tests)>15: del tests[7]
out=[[i,run(i)] for i in tests]
json.dump(out,open(D+'/test-sinh/'+MA+'.json','w'),indent=1,ensure_ascii=False)
print(MA,len(out),[o[:30] for _,o in out])
