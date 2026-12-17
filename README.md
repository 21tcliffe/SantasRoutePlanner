# 🎅 Santa’s Sleigh Optimiser

Santa’s navigation system has crashed on Christmas Eve. Your mission is to complete the starter program in this repository to calculate the **shortest possible delivery route** for the 50 houses listed in `houses.csv`.

---

## 📂 Repository Contents

* **Starter Code:** Contains the skeleton program to get you started.
* **`houseData.txt`:** The delivery data for 50 houses.

### Data Format (`houseData.txt`)

| Column | Description | Example |
| :--- | :--- | :--- |
| `HouseID` | Unique identifier for the house | `H01` |
| `X` | X-coordinate (between `-50` and `50`) | `12` |
| `Y` | Y-coordinate (between `-50` and `50`) | `34` |
| `Weight` | Parcel weight in kg | `18` |
| `Status` | Either `Nice` or `Naughty` | `Nice` |

---

## 📜 The Rules

1. **Start & Finish:** The sleigh always begins at the North Pole `(0, 0)` and must return to `(0, 0)` at the end of the night.
2. **Naughty List:** Do **not** visit any house marked as `Naughty`.
3. **Distance Formula:** Calculate the straight-line distance between two points $(x_1, y_1)$ and $(x_2, y_2)$ using Pythagoras:

$$\text{distance} = \sqrt{(x_2 - x_1)^2 + (y_2 - y_1)^2}$$

4. **Output:** Your program must print the **total distance travelled** (rounded to 2 decimal places) and the **order of `HouseID`s visited**.

---

## 🎯 Challenges

Work through the tiers in order. Record your total distance at the end of each tier to track your improvements.

### 🥉 Bronze: The Basic Route
- [ ] Read `houses.csv` into your program.
- [ ] Filter out all `Naughty` houses and print how many `Nice` houses remain.
- [ ] Calculate the total distance if Santa visits the `Nice` houses **in the exact order they appear in the file**, starting and ending at `(0, 0)`.
- [ ] **Checkpoint:** Note down this distance—this is your baseline score to beat.

### 🥈 Silver: Nearest Neighbour Algorithm
Instead of visiting houses in file order, implement a **Nearest Neighbour** algorithm:
- [ ] Start at `(0, 0)`.
- [ ] Find the **unvisited** `Nice` house with the shortest distance from your current location.
- [ ] Fly there, add the distance to your total, and mark the house as visited.
- [ ] Repeat until all `Nice` houses have been visited, then fly back to `(0, 0)`.
- [ ] Print your new total distance and the **percentage reduction** compared to your Bronze score.

### 🥇 Gold: Sleigh Capacity & Reloading
The sleigh has a maximum load of **100 kg**.
- [ ] Track the current weight on the sleigh.
- [ ] Before flying to the next house, check if `current_weight + next_house_weight` exceeds `100`.
- [ ] If it does, Santa must fly back to `(0, 0)` to reload (adding the return distance to the total and resetting `current_weight` to `0`) before flying to that house.
- [ ] Print the total distance, the number of reload trips made, and the route broken down by trip (e.g., `Trip 1: H04 -> H12 -> H29 -> North Pole`).

### 🏆 Extension: Beat the Algorithm (Leaderboard)
Nearest Neighbour is fast, but it isn't always optimal—especially with a 100 kg weight limit. Modify your Gold-tier algorithm to achieve the **lowest possible total distance** while still obeying every rule.

**Ideas to try:**
* **Smart Reloading:** If the *nearest* house won't fit on the sleigh, check if a *slightly further* house with a lighter parcel will fit before returning to `(0, 0)`.
* **2-Opt Swapping:** Take your finished route and test if swapping the order of any two houses within the same trip reduces the total distance.
* **Heavy First:** Prioritise delivering heavier parcels early so you aren't left with awkward weights at the end of a trip.
