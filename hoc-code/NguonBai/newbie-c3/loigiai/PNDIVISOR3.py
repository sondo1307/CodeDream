import sys
n,m=map(int,sys.stdin.read().split())
def f(x):
  if x%15==0: return 'FizzBuzz'
  if x%3==0: return 'Fizz'
  if x%5==0: return 'Buzz'
  return str(x)
sys.stdout.write(' '.join(f(x) for x in range(n,m-1,-1))+'\n')
