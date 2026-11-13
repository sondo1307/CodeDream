import json,random,subprocess,os
random.seed(113)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
T=["1 1 1\n1 1 1\n","31 12 1000000000\n1 1 1000000000\n","1 1 1\n31 12 1000000000\n","5 6 2000\n5 6 2001\n","5 6 2001\n5 6 2000\n","5 6 2000\n5 7 2000\n","5 7 2000\n5 6 2000\n","4 6 2000\n5 6 2000\n","6 6 2000\n5 6 2000\n","31 1 2005\n1 2 2005\n","1 12 1999\n31 1 2000\n"]
for _ in range(4):
    T.append("%d %d %d\n%d %d %d\n"%(R(1,28),R(1,12),R(1990,2010),R(1,28),R(1,12),R(1990,2010)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNDOB.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNDOB.json','w'),indent=1)
print('PNDOB',[o.strip().replace(chr(10),'/') for _,o in out])
