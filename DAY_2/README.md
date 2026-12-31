# FleetGo – MongoDB Practical Assignment
**Name:** Yazhini R
**Database:** `fleetgo_rental`
**Collection:** `vehicles`
**MongoDB Shell:** mongosh 2.14.4

## Project Overview
This assignment demonstrates MongoDB CRUD operations using a FleetGo vehicle rental database.

The practical covers:

- Database and collection creation
- Document insertion
- Read operations and query operators
- Embedded documents and arrays
- Projection, sorting and pagination
- Update, replacement and upsert
- Delete operations and final verification

---

# Section A – Database Creation and Insertion

## Q1. Create database and collection

```
show dbs
use fleetgo_rental
db.createCollection("vehicles")
show collections
```
<img width="940" height="464" alt="image" src="https://github.com/user-attachments/assets/713e55fd-bd6c-42bd-95fa-b20f03ba6fb1" />

**Expected:** Database `fleetgo_rental` and collection `vehicles` are created.

## Q2. Insert V101 using insertOne()

```
db.vehicles.insertOne({
    vehicleId: "V101",
    name: "Swift",
    category: "Hatchback",
    dailyRate: 1400,
    availableUnits: 6,
    active: true,
    branch: {
        code: "CHN-01",
        city: "Chennai"
    },
    specifications: {
        seats: 5,
        fuel: "Petrol",
        transmission: "Manual"
    },
    tags: ["budget", "city"],
    pickupSlots: [
        { shift: "Morning", units: 4 },
        { shift: "Evening", units: 2 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
})

db.vehicles.findOne({ vehicleId: "V101" })
```
<img width="940" height="529" alt="image" src="https://github.com/user-attachments/assets/865458ad-f26c-44f8-a329-57716e9b0883" />
<img width="940" height="420" alt="image" src="https://github.com/user-attachments/assets/cd874ffc-1529-4829-99ae-7658307e5709" />

**Expected:** One document inserted successfully.

## Q3. Insert V102 to V110 using insertMany()

```
db.vehicles.insertMany([
    {
        vehicleId: "V102",
        name: "Baleno",
        category: "Hatchback",
        dailyRate: 1600,
        availableUnits: 4,
        active: true,
        branch: { code: "CBE-01", city: "Coimbatore" },
        specifications: { seats: 5, fuel: "Petrol", transmission: "Automatic" },
        tags: ["budget", "city"],
        pickupSlots: [
            { shift: "Morning", units: 0 },
            { shift: "Evening", units: 4 }
        ],
        insuranceIncluded: true,
        createdAt: ISODate("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V103",
        name: "City",
        category: "Sedan",
        dailyRate: 2200,
        availableUnits: 3,
        active: true,
        branch: { code: "CHN-01", city: "Chennai" },
        specifications: { seats: 5, fuel: "Petrol", transmission: "Manual" },
        tags: ["business", "city"],
        pickupSlots: [
            { shift: "Morning", units: 2 },
            { shift: "Evening", units: 1 }
        ],
        createdAt: ISODate("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V104",
        name: "Verna",
        category: "Sedan",
        dailyRate: 2400,
        availableUnits: 0,
        active: false,
        branch: { code: "BLR-01", city: "Bengaluru" },
        specifications: { seats: 5, fuel: "Petrol", transmission: "Automatic" },
        tags: ["business", "premium"],
        pickupSlots: [
            { shift: "Morning", units: 0 },
            { shift: "Evening", units: 0 }
        ],
        insuranceIncluded: false,
        createdAt: ISODate("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V105",
        name: "Creta",
        category: "SUV",
        dailyRate: 2800,
        availableUnits: 5,
        active: true,
        branch: { code: "CBE-01", city: "Coimbatore" },
        specifications: { seats: 5, fuel: "Diesel", transmission: "Automatic" },
        tags: ["family", "premium"],
        pickupSlots: [
            { shift: "Morning", units: 3 },
            { shift: "Evening", units: 2 }
        ],
        insuranceIncluded: true,
        createdAt: ISODate("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V106",
        name: "Seltos",
        category: "SUV",
        dailyRate: 2800,
        availableUnits: 2,
        active: true,
        branch: { code: "CHN-01", city: "Chennai" },
        specifications: { seats: 5, fuel: "Diesel", transmission: "Manual" },
        tags: ["family", "business"],
        pickupSlots: [
            { shift: "Morning", units: 0 },
            { shift: "Evening", units: 2 }
        ],
        insuranceIncluded: true,
        createdAt: ISODate("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V107",
        name: "Innova",
        category: "Van",
        dailyRate: 3800,
        availableUnits: 4,
        active: true,
        branch: { code: "BLR-01", city: "Bengaluru" },
        specifications: { seats: 7, fuel: "Diesel", transmission: "Automatic" },
        tags: ["family", "airport"],
        pickupSlots: [
            { shift: "Morning", units: 2 },
            { shift: "Evening", units: 2 }
        ],
        insuranceIncluded: true,
        createdAt: ISODate("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V108",
        name: "Ertiga",
        category: "Van",
        dailyRate: 2600,
        availableUnits: 1,
        active: true,
        branch: { code: "CBE-01", city: "Coimbatore" },
        specifications: { seats: 7, fuel: "Petrol", transmission: "Manual" },
        tags: ["family", "budget"],
        pickupSlots: [
            { shift: "Morning", units: 1 },
            { shift: "Evening", units: 0 }
        ],
        createdAt: ISODate("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V109",
        name: "Nexon EV",
        category: "SUV",
        dailyRate: 3000,
        availableUnits: 3,
        active: true,
        branch: { code: "BLR-01", city: "Bengaluru" },
        specifications: { seats: 5, fuel: "Electric", transmission: "Automatic" },
        tags: ["eco", "premium"],
        pickupSlots: [
            { shift: "Morning", units: 2 },
            { shift: "Evening", units: 1 }
        ],
        insuranceIncluded: true,
        createdAt: ISODate("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V110",
        name: "Tiago EV",
        category: "Hatchback",
        dailyRate: 1800,
        availableUnits: 0,
        active: false,
        branch: { code: "CHN-01", city: "Chennai" },
        specifications: { seats: 5, fuel: "Electric", transmission: "Automatic" },
        tags: ["eco", "budget"],
        pickupSlots: [
            { shift: "Morning", units: 0 },
            { shift: "Evening", units: 0 }
        ],
        createdAt: ISODate("2026-12-01T00:00:00Z")
    }
])

db.vehicles.countDocuments()
db.vehicles.find().pretty()
```
<img width="944" height="443" alt="image" src="https://github.com/user-attachments/assets/4b8cb36c-9e99-4eac-b5e7-33e726959af0" />
<img width="954" height="444" alt="image" src="https://github.com/user-attachments/assets/e828f445-a110-4eef-9e24-dc6d6f842363" />
<img width="951" height="446" alt="image" src="https://github.com/user-attachments/assets/3e642c38-95ba-49b9-979c-ad176dda2fb9" />
<img width="965" height="445" alt="image" src="https://github.com/user-attachments/assets/601c261b-daa9-4b93-81a8-a49c61b8dc32" />
<img width="965" height="450" alt="image" src="https://github.com/user-attachments/assets/dcab0f82-80f0-4d5a-8cdf-1d896b745e8c" />
<img width="961" height="453" alt="image" src="https://github.com/user-attachments/assets/433f7e23-c0eb-4449-9313-0256e64f8aa5" />
<img width="956" height="457" alt="image" src="https://github.com/user-attachments/assets/5fdc243c-08f9-4725-83ec-748f70d75813" />
<img width="961" height="454" alt="image" src="https://github.com/user-attachments/assets/c0ce3a43-ed96-4242-9a57-ec4e09f4b412" />
<img width="965" height="449" alt="image" src="https://github.com/user-attachments/assets/f116ffb6-a679-40f5-8c2f-ec05716c1541" />
<img width="863" height="334" alt="image" src="https://github.com/user-attachments/assets/825c3d35-8e5b-4c5c-9ae7-040d0a4b5427" />
<img width="981" height="401" alt="image" src="https://github.com/user-attachments/assets/ef8dcaf3-a572-49e4-a1d6-c8bf23827aad" />
<img width="988" height="472" alt="image" src="https://github.com/user-attachments/assets/326bae11-359e-4511-80ca-8081ac4c0b22" />
<img width="988" height="494" alt="image" src="https://github.com/user-attachments/assets/4f5b1ad6-f09d-4de9-ab32-b5dfe9ca8146" />
<img width="986" height="439" alt="image" src="https://github.com/user-attachments/assets/18d530fb-f38d-4659-b606-7af9af121ffd" />
<img width="986" height="265" alt="image" src="https://github.com/user-attachments/assets/3b0bab5a-9471-455c-8dc3-95f7025f5873" />


**Expected:** Nine documents inserted. Total documents: 10.


## Q4. Verify V105 in MongoDB

```
db.vehicles.findOne({ vehicleId: "V105" })
```
In MongoDB Compass, use this filter:

```
{ vehicleId: "V105" }
```

<img width="940" height="287" alt="image" src="https://github.com/user-attachments/assets/da913c2f-2a2a-4c36-a3ca-3b866c462445" />
<img width="940" height="522" alt="image" src="https://github.com/user-attachments/assets/48f2febc-3f78-40fb-988d-bcd1a4e55a23" />
<img width="940" height="265" alt="image" src="https://github.com/user-attachments/assets/ad6cfb56-6de9-4134-ba71-ccfb6bc8796d" />

**Expected:** V105 – Creta document is displayed.

---

# Section B – Read Operations and Filters

## Q5. Equality and inequality

```
db.vehicles.find({ category: { $eq: "SUV" } })


db.vehicles.find({ category: { $ne: "SUV" } })
```

<img width="940" height="481" alt="image" src="https://github.com/user-attachments/assets/304b4b65-c2be-484a-93f9-e7014dcd0fad" />
<img width="972" height="401" alt="image" src="https://github.com/user-attachments/assets/9773d6a0-02a1-43c6-b1ed-defc34a72a49" />
<img width="972" height="426" alt="image" src="https://github.com/user-attachments/assets/dce762a5-623c-4baf-b193-68aa8fc23db2" />

**Expected counts:** 3 and 7.

## Q6. Greater than and greater than or equal to

```
db.vehicles.find({ dailyRate: { $gt: 2400 } })

db.vehicles.find({ dailyRate: { $gte: 2800 } })
```
<img width="940" height="528" alt="image" src="https://github.com/user-attachments/assets/ab629886-6c2a-4ccf-a4d8-6ec6bb52bb8e" />
<img width="940" height="282" alt="image" src="https://github.com/user-attachments/assets/d2bbc313-39fb-4cf3-99f1-3d7ab0fcacad" />
<img width="940" height="528" alt="image" src="https://github.com/user-attachments/assets/bd075d21-f4ef-4c6b-b371-946ef758a484" />

**Expected counts:** 5 and 4.

## Q7. Less than and less than or equal to

```
db.vehicles.find({ availableUnits: { $lt: 3 } })

db.vehicles.find({ availableUnits: { $lte: 1 } })
```

<img width="940" height="513" alt="image" src="https://github.com/user-attachments/assets/2e489abb-99b7-4e73-86d9-c4d78ca31637" />
<img width="940" height="470" alt="image" src="https://github.com/user-attachments/assets/2f377f94-e661-4851-a9b7-7b3d386c0bb3" />

**Expected counts:** 4 and 3.

## Q8. Range query using $gte and $lte

```
db.vehicles.find({
    dailyRate: {
        $gte: 1600,
        $lte: 2800
    }
})
```

<img width="940" height="528" alt="image" src="https://github.com/user-attachments/assets/5cd069d8-3276-4028-b6fd-0337eb0aa7d4" />
<img width="940" height="432" alt="image" src="https://github.com/user-attachments/assets/a5638fbb-835c-4e92-8585-42bde540e407" />

**Expected count:** 6.

## Q9. Using $in and $nin

```
db.vehicles.find({
    category: { $in: ["Hatchback", "Sedan"] }
})

db.vehicles.find({
    category: { $nin: ["Hatchback", "Sedan"] }
})
```

<img width="806" height="459" alt="image" src="https://github.com/user-attachments/assets/53936777-c943-4f66-9dd4-81c2931dfd12" />
<img width="940" height="682" alt="image" src="https://github.com/user-attachments/assets/de5c31f3-d04e-466a-97fe-ba681d3feb77" />

**Expected counts:** 4 and 6.

## Q10. Using $and

```
db.vehicles.find({
    $and: [
        { active: true },
        { dailyRate: { $lte: 2800 } },
        { availableUnits: { $gte: 2 } }
    ]
})
```

<img width="596" height="914" alt="image" src="https://github.com/user-attachments/assets/0f859854-b92f-4d81-bcf4-2df0a445ca9d" />

**Expected count:** 5.

## Q11. Using $or

```
db.vehicles.find({
    $or: [
        { active: false },
        { dailyRate: { $lt: 1500 } }
    ]
})
```

<img width="940" height="873" alt="image" src="https://github.com/user-attachments/assets/551e8374-81a3-480f-a9c5-3af536c67626" />

**Expected count:** 3.

## Q12. Using regular expressions

```
db.vehicles.find({
    name: { $regex: "^s", $options: "i" }
})

db.vehicles.find({
    name: { $regex: "EV$" }
})
```

<img width="940" height="685" alt="image" src="https://github.com/user-attachments/assets/724cc7bb-15ac-4a0b-9c29-ce4089de829a" />
<img width="940" height="596" alt="image" src="https://github.com/user-attachments/assets/d3aba77f-567b-41ca-87e8-eb2d8bab2570" />

**Expected counts:** 2 and 2.

## Q13. Checking field existence

```
db.vehicles.find({
    insuranceIncluded: { $exists: true }
})

db.vehicles.find({
    insuranceIncluded: { $exists: false }
})
```

<img width="805" height="839" alt="image" src="https://github.com/user-attachments/assets/7ae11d83-07dd-4384-9e8e-e704ed9d6192" />
<img width="806" height="579" alt="image" src="https://github.com/user-attachments/assets/c5cfb06d-dbae-40a4-b9ec-31c1eb03c974" />
<img width="940" height="776" alt="image" src="https://github.com/user-attachments/assets/721f8f5a-9664-4ead-a734-cdd8b33cf6d0" />

**Expected counts:** 7 and 3.

---

# Section C – Embedded Documents and Arrays

## Q14. Query nested branch city

```
db.vehicles.find(
    { "branch.city": "Chennai" },
    { vehicleId: 1, name: 1, branch: 1, _id: 0 }
)
```

<img width="940" height="779" alt="image" src="https://github.com/user-attachments/assets/7e1210ca-f32a-4dd3-9170-605939c21a11" />

**Expected count:** 3.

## Q15. Query nested specifications

```
db.vehicles.find({
    "specifications.seats": { $gte: 7 },
    "specifications.transmission": "Automatic"
})
```

<img width="940" height="426" alt="image" src="https://github.com/user-attachments/assets/73bd024f-0293-4da5-80f9-4c3fc1379a2f" />

**Expected:** V107 – Innova.

## Q16. Find electric vehicles with available units

```
db.vehicles.find({
    "specifications.fuel": "Electric",
    availableUnits: { $gte: 1 }
}).sort({ dailyRate: 1 })
```

<img width="940" height="396" alt="image" src="https://github.com/user-attachments/assets/505cd742-848a-48c8-a9ec-d175c484d938" />

**Expected:** V109 – Nexon EV.

## Q17. Query arrays using direct match and $all

```
db.vehicles.find({ tags: "family" })

db.vehicles.find({
    tags: { $all: ["family", "premium"] }
})
```

<img width="598" height="505" alt="image" src="https://github.com/user-attachments/assets/7ea68d87-8a78-4c91-9bbc-c393e535493b" />
<img width="940" height="352" alt="image" src="https://github.com/user-attachments/assets/d8414dd2-0085-4a6b-a599-77433f95d550" />

**Expected counts:** 4 and 1.

## Q18. Query arrays using $in

```
db.vehicles.find({
    tags: { $in: ["eco", "budget", "airport"] }
})
```

<img width="940" height="479" alt="image" src="https://github.com/user-attachments/assets/4f3af47f-3b16-4d72-b009-04ea4e079906" />
<img width="940" height="409" alt="image" src="https://github.com/user-attachments/assets/cc5e74c9-9372-4789-9426-a3720cd669dc" />

**Expected count:** 6.

## Q19. Use $elemMatch for Morning pickup slots

```
db.vehicles.find({
    pickupSlots: {
        $elemMatch: {
            shift: "Morning",
            units: { $gte: 1 }
        }
    }
})
```

<img width="840" height="713" alt="image" src="https://github.com/user-attachments/assets/a2d55483-2a2a-40ba-811e-dc554002952d" />
<img width="842" height="508" alt="image" src="https://github.com/user-attachments/assets/a8467ead-7814-414f-bfa4-e2cc0e2e20b9" />

**Expected count:** 6.

## Q20. Use $elemMatch for Evening pickup slots

```
db.vehicles.find({
    pickupSlots: {
        $elemMatch: {
            shift: "Evening",
            units: { $gte: 2 }
        }
    }
})
```

<img width="940" height="1241" alt="image" src="https://github.com/user-attachments/assets/005cf1bd-1ef4-4b22-b9ca-37f9bb87be2c" />

**Expected count:** 5.

---

# Section D – Projection, Sorting and Pagination

## Q21. Display selected fields

```
db.vehicles.find(
    { active: true },
    { vehicleId: 1, name: 1, dailyRate: 1, _id: 0 }
)
```

<img width="940" height="393" alt="image" src="https://github.com/user-attachments/assets/7314097c-1eb2-4e54-9afa-dc43e5fc8b80" />

**Expected count:** 8.

## Q22. Exclude selected fields

```
db.vehicles.find(
    {},
    { tags: 0, pickupSlots: 0 }
)
```

<img width="699" height="719" alt="image" src="https://github.com/user-attachments/assets/eefbf73e-daa2-40a1-a1f1-ee2a6fd2e040" />
<img width="695" height="650" alt="image" src="https://github.com/user-attachments/assets/dbb71271-45dd-4d90-b8ba-7930d66325f4" />

**Expected:** All 10 documents without tags and pickupSlots.

## Q23. Projection with nested fields

```
db.vehicles.find(
    { availableUnits: { $gte: 3 } },
    {
        name: 1,
        "branch.city": 1,
        "specifications.seats": 1,
        _id: 0
    }
)
```

<img width="738" height="778" alt="image" src="https://github.com/user-attachments/assets/bb0d87e8-e337-4b2a-b29e-4d8f2591d1e5" />

**Expected count:** 5.

## Q24. Sort active vehicles by daily rate

```
db.vehicles.find({ active: true })
    .sort({ dailyRate: -1, vehicleId: 1 })
```

<img width="695" height="677" alt="image" src="https://github.com/user-attachments/assets/98458782-af03-489b-8641-2029a4411b87" />
<img width="701" height="654" alt="image" src="https://github.com/user-attachments/assets/bda63a14-7f61-4f10-98d1-c62db454dcae" />

**Expected:** 8 active vehicles in descending daily-rate order.

## Q25. Display the three cheapest available active vehicles

```
db.vehicles.find(
    {
        active: true,
        availableUnits: { $gt: 0 }
    },
    {
        vehicleId: 1,
        name: 1,
        dailyRate: 1,
        availableUnits: 1,
        _id: 0
    }
).sort({ dailyRate: 1, vehicleId: 1 }).limit(3)
```

<img width="856" height="583" alt="image" src="https://github.com/user-attachments/assets/637e2103-61cd-4ccf-b080-b66672511c9f" />

**Expected:** V101, V102 and V108.

## Q26. Pagination using skip() and limit()
**Page 1:**

```
db.vehicles.find({ active: true })
    .sort({ dailyRate: 1, vehicleId: 1 })
    .skip(0)
    .limit(3)
```

<img width="730" height="520" alt="image" src="https://github.com/user-attachments/assets/23df6e43-24de-457e-8c60-45466563c5cf" />

**Page 2:**

```
db.vehicles.find({ active: true })
    .sort({ dailyRate: 1, vehicleId: 1 })
    .skip(3)
    .limit(3)
```

<img width="749" height="703" alt="image" src="https://github.com/user-attachments/assets/10d2854d-43fe-4e26-ace8-2195dcbb0788" />

**Expected:**

- Page 1: V101, V102, V103.
- Page 2: V108, V106, V105.

---

# Section E – Update, Replacement and Upsert

## Q27. Update individual fields using $set

```
db.vehicles.updateOne(
    { vehicleId: "V103" },
    { $set: { dailyRate: 2350 } }
)

db.vehicles.updateOne(
    { vehicleId: "V105" },
    { $set: { "specifications.transmission": "Manual" } }
)

db.vehicles.find({
    vehicleId: { $in: ["V103", "V105"] }
}).pretty()
```

<img width="751" height="278" alt="image" src="https://github.com/user-attachments/assets/41ce1868-e66a-4e7d-8b1d-1245a847d7a9" />
<img width="714" height="276" alt="image" src="https://github.com/user-attachments/assets/c01f85f6-dd81-4682-860f-8127a40c7d77" />
<img width="662" height="484" alt="image" src="https://github.com/user-attachments/assets/2173b843-7e7a-4d7b-979d-650fb3ce42d9" />

**Expected:**

- V103 dailyRate becomes 2350.
- V105 transmission becomes Manual.

## Q28. Update multiple documents using updateMany()
**Preview Coimbatore vehicles:**

```
db.vehicles.find({ "branch.city": "Coimbatore" })
```

<img width="724" height="549" alt="image" src="https://github.com/user-attachments/assets/a6aef262-268d-45f5-ac8d-81347ca48426" />

**Deactivate:**

```
db.vehicles.updateMany(
    { "branch.city": "Coimbatore" },
    { $set: { active: false } }
)
```

<img width="570" height="284" alt="image" src="https://github.com/user-attachments/assets/b3b13322-56d0-434a-9f52-cf7ab68f83c1" />

**Verify:**

```
db.vehicles.find({ "branch.city": "Coimbatore" })
```

<img width="671" height="646" alt="image" src="https://github.com/user-attachments/assets/399d90a1-93a1-41d9-adcc-e1cf75313f40" />

**Reactivate:**

```
db.vehicles.updateMany(
    { "branch.city": "Coimbatore" },
    { $set: { active: true } }
)
```

<img width="570" height="290" alt="image" src="https://github.com/user-attachments/assets/98138898-54f6-4913-a5a1-d95d35757e6c" />

**Final verification:**

```
db.vehicles.find({ "branch.city": "Coimbatore" })
```

<img width="782" height="755" alt="image" src="https://github.com/user-attachments/assets/c158a315-b6ab-47b2-a8c0-24ea9f7983b1" />

**Expected:** Coimbatore vehicles are deactivated and then reactivated.

## Q29. Increment and decrement using $inc

```
db.vehicles.findOne(
    { vehicleId: "V101" },
    { vehicleId: 1, availableUnits: 1, pickupSlots: 1 }
)

db.vehicles.updateOne(
    { vehicleId: "V101" },
    { $inc: { availableUnits: 2 } }
)

db.vehicles.updateOne(
    {
        vehicleId: "V101",
        availableUnits: { $gte: 1 }
    },
    { $inc: { availableUnits: -1 } }
)

db.vehicles.findOne(
    { vehicleId: "V101" },
    { vehicleId: 1, availableUnits: 1, pickupSlots: 1 }
)
```

<img width="940" height="201" alt="image" src="https://github.com/user-attachments/assets/2cd07d47-eaf9-414d-9603-c96c66a65761" />
<img width="940" height="201" alt="image" src="https://github.com/user-attachments/assets/bee577b2-62d4-491d-a010-2962e5635e82" />
<img width="470" height="250" alt="image" src="https://github.com/user-attachments/assets/ffe9a7cd-e877-441d-a9ad-68f69fe912c9" />
<img width="940" height="198" alt="image" src="https://github.com/user-attachments/assets/1d69e23e-cd6f-454e-bd68-49a75415ca1a" />

**Expected:** V101 availableUnits changes from 6 to 8 and then to 7. Pickup slots remain unchanged.

## Q30. Modify arrays and remove a field

```
db.vehicles.updateOne(
    { vehicleId: "V107" },
    { $push: { tags: "weekend" } }
)

db.vehicles.updateOne(
    { vehicleId: "V108" },
    { $pull: { tags: "budget" } }
)

db.vehicles.updateOne(
    { vehicleId: "V104" },
    { $unset: { insuranceIncluded: "" } }
)

db.vehicles.find({
    vehicleId: { $in: ["V107", "V108", "V104"] }
}).pretty()
```

<img width="569" height="244" alt="image" src="https://github.com/user-attachments/assets/cb244916-9d03-42a9-bbec-0814c57f518a" />
<img width="559" height="276" alt="image" src="https://github.com/user-attachments/assets/07b994c9-4962-45fd-9450-3788e8f626ac" />
<img width="596" height="284" alt="image" src="https://github.com/user-attachments/assets/23a003cb-eb68-4f6a-8140-f434a943b19f" />
<img width="674" height="679" alt="image" src="https://github.com/user-attachments/assets/f4deb0e5-3367-4c9c-814b-ddf8188360d2" />

**Expected:**

- V107 gets the weekend tag.
- V108 loses the budget tag.
- V104 loses the insuranceIncluded field.

## Q31. Replace a complete document using replaceOne()

```
db.vehicles.findOne({ vehicleId: "V110" })

db.vehicles.replaceOne(
    { vehicleId: "V110" },
    {
        vehicleId: "V110",
        name: "Tiago EV Plus",
        category: "Hatchback",
        dailyRate: 1950,
        availableUnits: 2,
        active: true,
        branch: {
            code: "CHN-01",
            city: "Chennai"
        },
        specifications: {
            seats: 5,
            fuel: "Electric",
            transmission: "Automatic"
        },
        tags: ["eco", "city"],
        pickupSlots: [
            { shift: "Morning", units: 1 },
            { shift: "Evening", units: 1 }
        ],
        createdAt: ISODate("2026-12-01T00:00:00Z")
    }
)

db.vehicles.findOne({ vehicleId: "V110" })
```

<img width="940" height="307" alt="image" src="https://github.com/user-attachments/assets/42f9966f-7473-4afe-8b2c-fb9568361000" />
<img width="679" height="589" alt="image" src="https://github.com/user-attachments/assets/af21410c-201b-4a6f-9bfa-9808c358fd9f" />
<img width="825" height="56" alt="image" src="https://github.com/user-attachments/assets/17748210-f807-4469-a48a-d9c678ed70e1" />

**Expected:** V110 is replaced with the new Tiago EV Plus document.

## Q32. Insert or update using upsert
**First upsert – insert V111:**

```
db.vehicles.updateOne(
    { vehicleId: "V111" },
    {
        $set: {
            name: "Aura",
            category: "Sedan",
            dailyRate: 1900,
            availableUnits: 2,
            active: true,
            branch: {
                code: "CBE-01",
                city: "Coimbatore"
            },
            specifications: {
                seats: 5,
                fuel: "Petrol",
                transmission: "Manual"
            },
            tags: ["budget", "city"],
            pickupSlots: [
                { shift: "Morning", units: 1 },
                { shift: "Evening", units: 1 }
            ],
            insuranceIncluded: true
        },
        $setOnInsert: {
            createdAt: new Date()
        }
    },
    { upsert: true }
)
```

<img width="869" height="801" alt="image" src="https://github.com/user-attachments/assets/e020209a-10f8-4527-8b29-cc64eb7046dc" />
<img width="940" height="313" alt="image" src="https://github.com/user-attachments/assets/a5d9c06f-c27b-4435-b705-125d20e0faa8" />

**Second upsert – update V111:**

```
db.vehicles.updateOne(
    { vehicleId: "V111" },
    {
        $set: {
            name: "Aura",
            category: "Sedan",
            dailyRate: 2000,
            availableUnits: 2,
            active: true,
            branch: {
                code: "CBE-01",
                city: "Coimbatore"
            },
            specifications: {
                seats: 5,
                fuel: "Petrol",
                transmission: "Manual"
            },
            tags: ["budget", "city"],
            pickupSlots: [
                { shift: "Morning", units: 1 },
                { shift: "Evening", units: 1 }
            ],
            insuranceIncluded: true
        },
        $setOnInsert: {
            createdAt: new Date()
        }
    },
    { upsert: true }
)
```

<img width="641" height="675" alt="image" src="https://github.com/user-attachments/assets/3a248ddc-e333-468c-9dd9-b66c0e652c74" />

**Verify:**

```
db.vehicles.findOne({ vehicleId: "V111" })
db.vehicles.countDocuments({ vehicleId: "V111" })
```

<img width="814" height="71" alt="image" src="https://github.com/user-attachments/assets/96aa3d9f-6b6a-4d3e-b597-f5db2e7e9e19" />

**Expected:** Only one V111 document exists, with dailyRate 2000.

---

# Section F – Delete Operations and Final Verification

## Q33. Delete one document using deleteOne()
**Preview:**

```
db.vehicles.findOne({ vehicleId: "V104" })
```

<img width="940" height="309" alt="image" src="https://github.com/user-attachments/assets/c2fbab71-89c8-4f63-9109-f8d6bae01dc5" />

**Delete:**

```
db.vehicles.deleteOne({ vehicleId: "V104" })
```

<img width="753" height="45" alt="image" src="https://github.com/user-attachments/assets/3d3ff468-db7f-4cb8-a40f-a0ecdacce60e" />

**Verify:**

```
db.vehicles.findOne({ vehicleId: "V104" })
```

<img width="734" height="46" alt="image" src="https://github.com/user-attachments/assets/4d0cbd0b-bcc2-4033-a5b9-e84bde15f79f" />

**Expected:** One document deleted. Verification returns null.

## Q34. Delete multiple documents using deleteMany()
**Preview:**

```
db.vehicles.find({
    vehicleId: { $in: ["V102", "V106"] }
})
```

<img width="648" height="329" alt="image" src="https://github.com/user-attachments/assets/1cef9574-f50c-4abb-a65b-cebc67c23882" />

**Delete:**

```
db.vehicles.deleteMany({
    vehicleId: { $in: ["V102", "V106"] }
})
```

<img width="584" height="83" alt="image" src="https://github.com/user-attachments/assets/e7432fff-283d-4d40-ab47-6aae2c84bded" />

**Verify:**

```
db.vehicles.find({
    vehicleId: { $in: ["V102", "V106"] }
})
```

<img width="544" height="76" alt="image" src="https://github.com/user-attachments/assets/31d6f0a2-8106-4774-827b-a0812fdaf2b5" />

**Expected:** Two documents deleted. No matching documents remain.

## Q35. Final collection verification
**Check total document count:**

```
db.vehicles.countDocuments()
```

<img width="656" height="54" alt="image" src="https://github.com/user-attachments/assets/c4d9e75f-4134-439d-80f1-81f90b8fe990" />

**Verify the updated and retained vehicles:**

```
db.vehicles.find({
    vehicleId: {
        $in: ["V101", "V103", "V105", "V107", "V108", "V110", "V111"]
    }
}).pretty()
```

<img width="598" height="610" alt="image" src="https://github.com/user-attachments/assets/b1ea3df4-4a3b-4e85-b418-ee1b8e45a499" />
<img width="799" height="641" alt="image" src="https://github.com/user-attachments/assets/c8f2fcc9-943f-447f-97bf-2255ca93f55a" />

**Verify deleted vehicles:**

```
db.vehicles.find({
    vehicleId: {
        $in: ["V102", "V104", "V106"]
    }
})
```

<img width="623" height="69" alt="image" src="https://github.com/user-attachments/assets/b0a375d0-7e8c-4add-81f7-09f38849e525" />

**Display all remaining vehicles:**

```
db.vehicles.find().sort({ vehicleId: 1 }).pretty()
```


**Expected final count:** 8 documents.

### Final retained vehicle IDs

Vehicle ID | Vehicle Name

V101 | Swift

V103 | City

V105 | Creta

V107 | Innova

V108 | Ertiga

V109 | Nexon EV

V110 | Tiago EV Plus

V111 | Aura

### Final modifications

- V101 availableUnits: 7
- V103 dailyRate: 2350
- V105 transmission: Manual
- V107 tags include weekend
- V108 tags exclude budget
- V110 replaced with Tiago EV Plus
- V111 inserted and updated with dailyRate 2000
- V102, V104 and V106 deleted

---

# Final Result
Successfully completed the FleetGo MongoDB Practical Assignment covering all 35 questions.

The practical demonstrates database creation, insertion, querying, embedded documents, array operations, projection, sorting, pagination, updates, replacement, upsert, deletion and final verification.

**Final database:** `fleetgo_rental`
**Final collection:** `vehicles`
**Final document count:** 8

**Status:** All 35 questions completed.
