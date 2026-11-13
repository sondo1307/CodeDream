import json,random,subprocess,os
random.seed(49)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,2,3,4,5,10,20,50,88,100,1000,12345,54321,99999,100000]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNFIBO2.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFIBO2.json','w'),indent=1)
print(len(out))
