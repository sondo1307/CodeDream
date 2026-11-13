import json,random,subprocess,os
random.seed(56)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,2,3,8,10,255,256,1023,1024,10**9,2**29,2**30-1,random.randint(1,10**9),random.randint(1,10**6),999999999]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNBINARY.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNBINARY.json','w'),indent=1)
print(len(out))
