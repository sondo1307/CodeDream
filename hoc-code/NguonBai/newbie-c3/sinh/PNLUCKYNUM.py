import json,random,subprocess,os
random.seed(70)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,5,6,7,8,9,66,67,100,686,888,8888,88888,99999,100000]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNLUCKYNUM.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNLUCKYNUM.json','w'),indent=1)
print(len(out))
