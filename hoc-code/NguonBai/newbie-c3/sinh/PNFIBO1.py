import json,random,subprocess,os
random.seed(49)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,2,3,4,5,6,10,15,20,25,30,35,38,39,40]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNFIBO1.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFIBO1.json','w'),indent=1)
print(len(out))
