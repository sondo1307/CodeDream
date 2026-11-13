import json,random,subprocess,os
random.seed(42)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
def gen_diff():
    r=[]
    def mk(a): return '%d\n%s\n'%(len(a),' '.join(map(str,a)))
    r.append(mk([2,8,-2,10,4]));r.append(mk([1,1]));r.append(mk([-100000,100000]));r.append(mk([100000,-100000]))
    r.append(mk([5]*10));r.append(mk([0,0,0]));r.append(mk(list(range(1,100))));r.append(mk(list(range(50,0,-3))))
    r.append(mk([7,-3]))
    for k in [10,100,1000]: r.append(mk([random.randint(-10**5,10**5) for _ in range(k)]))
    r.append(mk([random.randint(-10**5,10**5) for _ in range(40000)]))
    r.append(mk([random.randint(-10,10) for _ in range(40000)]))
    a=[0]*100000;a[54321]=100000;a[54322]=-100000;r.append(mk(a))
    return r

ins=gen_diff()
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNDIFF.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNDIFF.json','w'),indent=1)
print(len(out))
