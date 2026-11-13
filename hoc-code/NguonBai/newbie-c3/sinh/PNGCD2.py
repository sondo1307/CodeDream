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

T('1\n1\n');T('1\n1000000000\n');T('2\n1000000000 999999999\n');T('4\n6 6 6 6\n')
T('3\n1000000000 500000000 250000000\n');T('5\n7 14 21 28 35\n');T('2\n999999937 999999937\n');T('3\n2 3 4\n')
for k in range(4):
    g=R(1,1000);n=R(2,20);T('%d\n%s\n'%(n,arr([g*R(1,10**9//g) for _ in range(n)])))
n=25000;g=R(1,10000);T('%d\n%s\n'%(n,arr([g*R(1,10**9//g) for _ in range(n)])))
n=25000;T('%d\n%s\n'%(n,arr([R(1,10**9) for _ in range(n)])))
n=25000;g=2**29;T('%d\n%s\n'%(n,arr([g]*n)))

while len(tests)>15: del tests[7]
out=[[i,run(i)] for i in tests]
json.dump(out,open(D+'/test-sinh/'+MA+'.json','w'),indent=1,ensure_ascii=False)
print(MA,len(out),[o[:30] for _,o in out])
