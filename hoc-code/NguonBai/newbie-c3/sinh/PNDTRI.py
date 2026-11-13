import json,random,subprocess,os
random.seed(42)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,2,3,4,5,6,7,8,9,10,1,10,5,7,2]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNDTRI.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNDTRI.json','w'),indent=1)
print(len(out))
