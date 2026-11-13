import json,random,subprocess,os
random.seed(42)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,3,7,9,11,13,17,37,41,49,63,81,91,97,99]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNFIND.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFIND.json','w'),indent=1)
print(len(out))
