import json,random,subprocess,os
random.seed(56)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,2,3,4,5,10,17,33,50,64,77,88,99,100,4]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNDEQTRI.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNDEQTRI.json','w'),indent=1)
print(len(out))
