import json,random,subprocess,os
random.seed(63)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,2,3,4,5,7,10,13,20,31,50,64,99,150,250]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNDTABLE3.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNDTABLE3.json','w'),indent=1)
print(len(out))
