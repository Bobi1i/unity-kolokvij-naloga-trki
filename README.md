# Unity – Interakcija in fizika: Trki

Demonstracija zaznavanja trkov v pogonu **Unity**: dve telesi trčita, igra pa dogodek izpiše v konzolo in na zaslon, skupaj s podatki o trku (relativna hitrost, impulz, točka stika).

![Posnetek demo igre](docs/screenshot.png)

*Krogla je trčila v kocko. Levo zgoraj so izpisani dogodki `OnCollisionEnter` in `OnCollisionExit` za obe telesi.*

### Video

▶️ [Kratek video demonstracije (docs/demo.mp4)](docs/demo.mp4): 13 sekund, dvakrat pritisnemo Space: krogla se po prvem trku odbije, ob drugem pritisku pa ponovno trči v kocko.

---

## 1. Izbrana tema in utemeljitev

- Trki so osnova skoraj vsake interaktivne igre. Brez njih ni streljanja, pobiranja predmetov ali izogibanja ovir.
- Unity ponuja sistem dogodkov (`OnCollisionEnter/Stay/Exit` in `OnTriggerEnter/Stay/Exit`). Zato ni treba ročno preverjati prekrivanja objektov, dovolj je, da napišemo metodo z ustreznim imenom.
- Objekt `Collision` poleg samega dogodka vrne tudi uporabne podatke: s katerim objektom je prišlo do trka, relativno hitrost, impulz in točke stika. Na podlagi teh podatkov se lahko igra odzove, npr. z močnejšim zvokom ob močnejšem udarcu.

---

## 2. Scenariji uporabe

1. **Izstrelki:** krogla zadene sovražnika, ki izgubi življenje.
2. **Pobiranje predmetov:** kovanci in power-upi  (`OnTriggerEnter`).
3. **Zvok in delci ob udarcu:** jakost zvoka je odvisna od `relativeVelocity`.
4. **Škoda v dirkalnih igrah:** poškodba avtomobila glede na `impulse` trka.
5. **Rušenje objektov:** igre v stilu "podri stolp", kjer se predmeti razletijo ob dovolj močnem udarcu.
6. **Zaznavanje tal:** igralec lahko skoči samo, ko se dotika tal (`OnCollisionStay`).
7. **Checkpointi in ciljne črte:** trigger cona zabeleži prihod igralca.
8. **Pasti:** lava ali bodice ob dotiku ponastavijo igralca.
9. **Športne igre:** odboj žoge z nastavljenim fizikalnim materialom (Bounciness).
10. **Sprožanje dogodkov v svetu:** vstop v območje odpre vrata ali zažene cutsceno.

---

## 3 Scena

| Objekt | Komponente | Namen |
|---|---|---|
| `Plane` | MeshCollider | tla |
| `Sphere` | Rigidbody (masa 1), SphereCollider s fizikalnim materialom `Odbojen`, `CollisionReporter`, `Launcher` | telo, ki ga izstrelimo |
| `Cube` | Rigidbody (masa 2), BoxCollider, `CollisionReporter` | telo, v katerega krogla trči |
| `Cilj` | BoxCollider z vključenim **Is Trigger** | cona, skozi katero telesa gredo, a sprožijo dogodek |
| `Canvas / Text (TMP)` | TextMeshPro | izpis dogodkov na zaslon |
| `EventLog` | `EventLog` | hrani zadnjih 8 dogodkov in jih prikaže |

Fizikalni material `Odbojen` ima Bounciness 0.6 in Bounce Combine `Maximum`, zato se krogla po trku odbije nazaj.

---

## 4. Ugotovitve

### Prednosti

- **Preprosta uporaba:** za odziv na trk je dovolj ena metoda z ustreznim imenom. Ni registracije poslušalcev ali ročnega preverjanja prekrivanja.
- **Veliko podatkov o trku:** `relativeVelocity`, `impulse` in kontaktne točke so na voljo takoj, brez dodatnega računanja.
- **Ločitev trk/trigger:** z enim potrditvenim poljem (Is Trigger) collider postane cona za zaznavanje, kar je zelo priročno za checkpointe in pobiranje predmetov.
- **Fizikalni materiali** omogočajo nastavljanje odboja in trenja brez kode.

### Slabosti

- **Dogodek prejmeta obe telesi.** Vsak trk se izpiše dvakrat, ker imata obe telesi skripto `CollisionReporter`. V pravi igri bi to lahko pomenilo npr. dvojno škodo, zato je treba logiko postaviti samo na eno stran.
- **Tihi pogoji.** Če nobeno telo nima Rigidbodyja (ali je ta kinematičen), se `OnCollision*` ne sproži. Unity pri tem ne izpiše nobenega opozorila, zato napako težko odkriješ.
- **Kratek stik.** Ker se krogla odbije takoj, izpis pokaže "stik je trajal 0.00 s". `OnCollisionStay` se v tem primeru skoraj ne pokliče, rumena barva ob trku pa je vidna le delček sekunde.
- **Trigger zmede začetnika.** Telesa gredo skozi steno z vključenim Is Trigger. To je pričakovano, a na prvi pogled deluje kot napaka.