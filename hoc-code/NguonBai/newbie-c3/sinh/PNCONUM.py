import json,random,subprocess,os
random.seed(49)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d\n'%n for n in [1,9,10,19,99,100002300,1234567,10**18,10**18-1,999999999999999999,123456789012345678,987654321987654321,random.randint(1,10**18),random.randint(1,10**9),38]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNCONUM.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNCONUM.json','w'),indent=1)
print(len(out))
