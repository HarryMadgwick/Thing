from collections import Counter
from Backend.everling.simulation import State, step, ACTIONS

s = State(seed=73)
counts = Counter()
low, high = s.needs.copy(), s.needs.copy()
for t in range(1, 30*86400+1):
    if step(s):
        counts[s.action] += 1
        for k,v in s.needs.items():
            low[k], high[k] = min(low[k], v), max(high[k], v)
        assert s.x**2+s.z**2 <= 15**2
    if t in (86400,604800,2592000):
        print(t, counts, flush=True)
        assert set(counts) == set(ACTIONS)
        assert all(0 <= low[k] < high[k] <= 100 for k in low)
        State.model_validate_json(s.model_dump_json())
print(low,high)
