import json,random,subprocess,os
random.seed(70)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,3,5,7,9,11,15,21,33,47,55,71,89,99,13]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNDHEXAGON.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNDHEXAGON.json','w'),indent=1)
print(len(out))
