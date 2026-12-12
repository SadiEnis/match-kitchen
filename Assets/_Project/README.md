# Match Kitchen

Bu klasör oyuna ait kod ve içeriktir. Unity şablonunun mevcut sahne/ayarları yerinde kalır.

| Klasör | Sorumluluk |
|---|---|
| Core/Recipes | Unity bilmeyen C# tarif kuralları ve bağımsız ilerleme |
| Core/Board | Tahtanın sabit düzeni ve her denemedeki taşlar |
| Editor/Board | Taş koyma ve kaldırma denemesi |
| Core/Matching | Tahtayı değiştirmeden eşleşen hücreleri bulma |
| Editor/Matching | Eşleşmeleri örnek düzenlerde ve kendi çizdiğin tahtada görme |
| Runtime/Data | Inspector'dan düzenlenen ScriptableObject tanımları |
| Editor/Recipes | Tarif Inspector'ı ve Recipe Playground; oyuncu build'ine girmez |
| Tests/EditMode | Core davranışları ve asset/snapshot sınırı |
| Content | Marul, domates ve salata örnek asset'leri |

## 3. Eşleşme bulma

**Match Kitchen > Match Playground** penceresini aç. Play Mode gerekmez. Fırçayı seçip hücrelere tıklayarak örnek düzeni değiştirebilirsin.

| Deneme | Beklenen sonuç |
|---|---|
| T şekli | İki üçlü bir hücreyi paylaşır. 5 taş işaretlenir. |
| Kesişim | İki beşli bir hücreyi paylaşır. 9 taş işaretlenir. |
| Kesinti | Kapalı hücre ve boşluk dizileri keser. 0 taş işaretlenir. |
| Kesinti örneğinde alttaki iki domates çiftinin arasına domates koy | 5 domates işaretlenir. Üstteki kapalı hücreye taş konamaz. |
| Boş tahtaya yalnızca çapraz üç marul koy | 0 taş işaretlenir. |

`MatchFinder.Find(board)` satırları ve sütunları tarar. Aynı malzemeden üçüncü taşı gördüğünde ilk ikisini de işaretler. Dizi uzarsa yeni taşları ekler. İki yön aynı işaret tablosunu kullandığı için kesişim bir kez sayılır. Sonuç sol alttan başlayarak satır satır okunur.

Tarama taşları silmez. Pencerede **Sil** fırçasıyla tahtayı elle düzenlersin. Test Runner içinde **EditMode > MatchFinderTests** grubunu açabilirsin.

## 2. Tahta veri modeli

Unity'de **Match Kitchen > Board Playground** menüsünü aç. Play Mode gerekmez.

1. Sol alttaki (0, 0) marulu seç ve **Taşı kaldır** düğmesine bas. Hücre boş kalır.
2. **Domates koy** düğmesine bas. Aynı koordinatta artık yeni bir taş var.
3. Ortadaki **Kapalı** hücrelerden birini seç. Burada taşın bulunmasına izin verilmez.
4. **Başlangıç düzenine dön** ile yeni bir deneme başlat. Sol altta tekrar marul görürsün.

`CellPosition` koordinatı belirtir. X sağa, Y yukarı artar. `BoardDefinition` boyutları, kapalı hücreleri ve başlangıç taşlarını saklar. `CreateState()` her denemeye ayrı bir taş dizisi verir.

`BoardState.GetTile` bir malzeme kimliği veya `null` döndürür. Hem boş hem de kapalı hücrelerde taş yoktur. İkisinin farkını `BoardDefinition.IsPlayable` belirtir. `RemoveTile` kaldırılan taşın kimliğini döndürür. İleride toplama hesabı bu değeri kullanabilir.

Örnek 5 × 4 tahta bellekte yaşar. Düşme, eşleşme ve siparişlere sayma bu adımın dışındadır. Test Runner'da **EditMode > BoardTests** aramasıyla altı senaryoyu çalıştırabilirsin.

## 1. Tarif örneği

1. `Content/Recipes/Salad` asset'ini seç. Ingredients altında Lettuce: 3 ve Tomato: 2 görürsün.
2. Inspector'daki **Recipe Playground'da aç** düğmesine bas; alternatif menü: **Match Kitchen > Recipe Playground**.
3. Play Mode gerekmez. Porsiyon 1 iken +3 lettuce, ardından +1 tomato düğmesine iki kez bas: tarif tamamlanır.
4. Porsiyonu 2 yap, **Yeni deneme / sıfırla** de. Hedefler 6 ve 4 olur; bütün marulları domateslerden önce toplayabilirsin.
5. Marul hedefi doluyken tekrar ekle. Fazlasının saklanmadığını görürsün.
6. **Yeni deneme** ilerlemeyi sıfırlar; Salad asset'inin miktarları değişmez.
7. Inspector'da marulu 5 yaparsan aktif deneme eski ihtiyacı korur; yeni deneme yeni miktarı alır. İşin sonunda örneği 3'e geri al (Undo da kullanılabilir).
8. **Window > General > Test Runner > EditMode** içinde MatchKitchen testlerini çalıştır.

## Kod akışı

`RecipeAsset.ToDefinition()` Inspector verisinden doğrulanmış bir snapshot üretir.
`RecipeDefinition.CreateProgress(servings)` her çağrıda yeni ilerleme oluşturur.
`RecipeProgress.Collect(id, amount)` kabul edilen miktarı döndürür; fazlayı saklamaz.

Örneğin 5 marul geldi, ihtiyaç 3: dönüş 3 olur. Gelecekte sipariş dağıtıcısı kalan 2'yi diğer uygun hedefe yönlendirebilir. Bu adımda kartlar henüz yok.

Tanım ve ilerleme ayrımı SRP'yi, Core'un Unity referansı olmaması bağımlılık sınırını uygular. Tek uygulaması olan basit sınıflara yapay interface eklenmedi.

Recipe Playground bir eğitim/debug aracıdır, ürün UI'ı değildir. Derleme/domain reload sonrası deneme sıfırlanabilir; **Yeni deneme** ile yeniden başlatılır. Oyun sahnesi ve tahta sonraki adımlardadır.
