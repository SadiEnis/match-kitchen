# Match Kitchen — ilk adım

Bu klasör oyuna ait kod ve içeriktir. Unity şablonunun mevcut sahne/ayarları yerinde kalır.

| Klasör | Sorumluluk |
|---|---|
| Core/Recipes | Unity bilmeyen C# tarif kuralları ve bağımsız ilerleme |
| Runtime/Data | Inspector'dan düzenlenen ScriptableObject tanımları |
| Editor/Recipes | Tarif Inspector'ı ve Recipe Playground; oyuncu build'ine girmez |
| Tests/EditMode | Core davranışları ve asset/snapshot sınırı |
| Content | Marul, domates ve salata örnek asset'leri |

## Unity'den takip et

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
