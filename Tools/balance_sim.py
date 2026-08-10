"""
Dice Alchemy balance simulator v9
Strategy: use ALL mod+reroll cards first to build dice, then apply best mult combo.
This matches how real players play — build then explode.
"""
import random, sys, itertools
from collections import Counter

def d6(): return random.randint(1, 6)

class Dice:
    def __init__(self, n=5, vals=None):
        self.n = n; self.vals = vals if vals else [d6() for _ in range(n)]
    def roll(self): self.vals = [d6() for _ in range(self.n)]
    def clone(self): return Dice(self.n, list(self.vals))
    def chips(self): return sum(self.vals) * 10

def apply_mod(card, dice):
    d = dice.clone(); v = d.vals
    if not v: return d
    imax = max(range(len(v)), key=lambda i: v[i])
    imin = min(range(len(v)), key=lambda i: v[i])
    if card=="a1": v[imin]+=1
    if card=="a2": v[imax]+=2
    if card=="a3": v[imax]+=3
    if card=="a8": v[imax]+=8
    if card=="x2": v[imax]=min(v[imax]*2,12)
    if card=="x3": v[imax]=min(v[imax]*3,12)
    if card=="cp": v.append(v[imax]); d.n+=1
    if card=="aa":
        for i in range(len(v)): v[i]+=1
    if card=="bl":
        for i in range(len(v)):
            if v[i]<=3: v[i]=4
    return d

MULT_DEFS = {
    "pr": lambda c: (2, sum(x//2 for x in c.values())*10) if any(x>=2 for x in c.values()) else (1,0),
    "3k": lambda c: (3, 0) if any(x>=3 for x in c.values()) else (1,0),
    "ev":  lambda c: (5, 0) if all(k%2==0 for k in c.keys()) else (1,0),
    "od":  lambda c: (5, 0) if all(k%2==1 for k in c.keys()) else (1,0),
    "fh":  lambda c: (8, 0) if (3 in c.values() and 2 in c.values()) else (1,0),
    "sr":  lambda c: check_straight(c),
    "x4":  lambda c: (4, 0),
    "ct":  lambda c: (1, 8),
    "cn":  lambda c: check_chain(c),
}

def check_straight(c):
    s = sorted(c.keys())
    return (4,0) if len(s)>=5 and any(s[i+4]-s[i]==4 for i in range(len(s)-4)) else (1,0)
def check_chain(c):
    v = []; 
    for k, cnt in sorted(c.items()):
        for _ in range(cnt): v.append(k)
    ch=1; mx=1
    for i in range(1,len(v)):
        if v[i]==v[i-1]: ch+=1
        else: mx=max(mx,ch); ch=1
    mx=max(mx,ch)
    return (mx,0) if mx>=2 else (1,0)

def score(dice, mults):
    base=dice.chips(); bonus=0; mul=1
    c=Counter(dice.vals)
    for m in mults:
        if m in MULT_DEFS:
            mm,bb=MULT_DEFS[m](c); mul*=mm; bonus+=bb
    return (base+bonus)*mul

def best_mult_score(dice, mults):
    """Max score from any 1 or 2 mult cards."""
    if not mults: return dice.chips()
    best=dice.chips()
    for m in mults: best=max(best,score(dice,[m]))
    for a,b in itertools.combinations(mults,2):
        best=max(best,score(dice,[a,b]))
    return best

MODS=["a1","a2","a3","a8","x2","x3","aa","cp","bl"]
MULTS=["pr","3k","ev","od","fh","sr","x4","ct","cn"]

START=["a1"]*3+["a2"]*3+["a3"]*2+["x2"]*2+["pr"]*3+["ev"]*1+["od"]*1+["reroll"]*2+["aa"]*1+["cp"]*1 + ["3k"]*1
REWARDS=MODS+MULTS

TARGETS=[
    [35,   60,   90  ], # A1
    [115,  150,  195 ], # A2
    [245,  320,  410 ], # A3
    [520,  670,  850 ], # A4
    [1050, 1350, 1750], # A5
    [2000, 2600, 3300], # A6
    [4000, 5200, 6800], # A7
    [8800, 11800,15200],# A8
]

def play_round(dice_in, hand, target):
    """Strategy: use mods/rerolls greedily to optimize dice, then mult."""
    cards=list(hand)
    d=dice_in.clone()
    d.roll()

    # Phase 1: apply all mod cards and rerolls
    mod_cards=[c for c in cards if c in MODS or c=="reroll"]
    mult_cards=[c for c in cards if c in MULTS]

    # Apply mods in optimal order: rerolls first, then best mods
    rerolls = [c for c in mod_cards if c=="reroll"]
    real_mods = [c for c in mod_cards if c!="reroll"]

    # Use rerolls
    for _ in range(len(rerolls)):
        # Lock high + pairs before reroll
        c=Counter(d.vals)
        locked=set()
        for i,v in enumerate(d.vals):
            if v>=5: locked.add(i)
        for val,cnt in c.items():
            if cnt>=2:
                for i,v in enumerate(d.vals):
                    if v==val: locked.add(i)
        for i in range(len(d.vals)):
            if i not in locked: d.vals[i]=d6()

    # Use mods greedily
    for mod_card in real_mods:
        # Try all mods, pick best
        best_midx=-1; best_sc=best_mult_score(d, mult_cards)
        for mi, mc in enumerate(real_mods):
            sd=apply_mod(mc, d)
            sc=best_mult_score(sd, mult_cards)
            if sc>best_sc: best_sc=sc; best_midx=mi

        if best_midx>=0:
            d=apply_mod(real_mods[best_midx], d)
            real_mods.pop(best_midx)

    # Check if we pass
    final_sc=best_mult_score(d, mult_cards)
    return final_sc>=target, d, mult_cards


def run_one():
    deck=list(START); dice=Dice()
    for ante in range(8):
        for ri,target in enumerate(TARGETS[ante]):
            hand=random.sample(deck, min(10, len(deck)))
            ok,dice,_=play_round(dice,hand,target)
            if not ok: return ante,ri
        for _ in range(6): deck.append(random.choice(REWARDS))
    return 8,0

if __name__=="__main__":
    N=int(sys.argv[1]) if len(sys.argv)>1 else 3000
    print(f"Simulating {N} games (all-mod-then-mult strategy)...", flush=True)
    dist=Counter(); fail=Counter()
    for i in range(N):
        a,r=run_one()
        dist[a]+=1
        if a<8: fail[(a,r)]+=1
        if (i+1)%500==0: print(f"  {i+1}/{N}...", flush=True)

    print(f"\n{'='*55}")
    print(f"  Dice Alchemy Balance v9 — {N} games (build then explode)")
    print(f"{'='*55}")
    print(f"  {'Ante':>6} {'Games':>8} {'Rate':>8}  {'Bar'}")
    print(f"  {'-'*42}")
    for i in range(9):
        c=dist.get(i,0)
        bar="█"*max(1,int(c/N*40))
        print(f"  {i:>6}  {c:>7}  {c/N*100:>6.1f}%  {bar}")
    wr=dist.get(8,0)/N; avg=sum(k*v for k,v in dist.items())/N
    print(f"\n  通关率: {wr*100:.1f}%  平均: {avg:.2f}/8")
    if fail:
        print(f"  失败断点:")
        for (a,r),c in sorted(fail.items(),key=lambda x:(x[0][0],x[0][1],-x[1]))[:12]:
            if c>=N*0.01: print(f"    A{a+1}R{r+1}: {c:>5} ({c/N*100:.1f}%)")
