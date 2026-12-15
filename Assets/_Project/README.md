# Match Kitchen

Bu klasör oyuna ait kod ve içeriktir. Unity şablonunun mevcut sahne/ayarları yerinde kalır.

| Klasör | Sorumluluk |
|---|---|
| Core/Recipes | Unity bilmeyen C# tarif kuralları ve bağımsız ilerleme |
| Core/Board | Tahta düzeni, temizleme, yerçekimi ve ağırlıklı taş üretimi |
| Editor/Board | Taş koyma ve kaldırma denemesi |
| Core/Matching | Eşleşmeleri bulma, takası doğrulama ve geçersiz takası geri alma |
| Editor/Matching | Eşleşme, takas, temizleme, düşüş ve dolum önizlemesi |
| Runtime/Data | Inspector'dan düzenlenen ScriptableObject tanımları |
| Runtime/Gameplay | Tahtayı kurma, çizme, ekrana sığdırma ve oyuncu girdisini işleme |
| Scenes | Gameplay sahnesi |
| Editor/Recipes | Tarif Inspector'ı ve Recipe Playground; oyuncu build'ine girmez |
| Tests/EditMode | Core davranışları ve asset/snapshot sınırı |
| Content | Malzemeler, tarifler, başlangıç düzenleri, sprite'lar ve prefab'lar |

## 13. Dolum animasyonu

`Scenes/Gameplay.unity` sahnesini aç ve Play'e bas. **Gameplay > Swap Animator > Gravity > One Cell Seconds** değerini 0,5 yaparak hem düşüşü hem dolumu yavaş izleyebilirsin.

1. Sol alt köşedeki limonu sağa sürükle. İkinci sütundaki beş taş düştükten sonra tahtanın üst kenarından üç yeni taş girer. İlk giren taş en derine düşer. Tahta 64 taşa döner.
2. **Gameplay > Game Bootstrap > ⋮ > Restart Swap Preview** ile yeniden başlat. Üst sırada soldan ikinci marulu aşağı sürükle. Mevcut taşlar düşmeden ilk üç sütuna birer taş gelmeli.
3. Dolum sırasında ekran oranını değiştir. Çerçevenin dışında bekleyen taşlar görünmemeli. Hareket sürerken yeniden başlatırsan eski sıra iptal edilmeli ve tüm taşlar ilk konumlarına dönmeli.

**Content > Boards > Prototype01 > Refill Pool** malzeme listesini ve ağırlıkları saklar. İlk örnekte beş malzemenin de ağırlığı 1. Ağırlığı toplam ağırlığa böldüğünde tek seçimdeki olasılığı bulursun. Yeni malzemenin görselini **Board > Board View > Tiles** listesine de ekle.

**Gameplay > Game Bootstrap > Use Fixed Seed** varsayılan olarak kapalıdır. Her Play veya **Restart Swap Preview** yeni bir seed seçer. Aynı oturumdaki çekilişler tek bir diziden ilerler. Rastgele seçim aynı malzemeyi art arda üretebilir.

Bir sonucu tekrar görmek için dolumdan sonra **Game Bootstrap > ⋮ > Log Last Refill** seç. Console'da o denemenin seed'i, her hedef hücre için üretilen malzeme ve atanan sprite adı görünür. **Use Fixed Seed** seçeneğini aç, **Preview Seed** alanına bu sayıyı yaz ve önizlemeyi yeniden başlat. Havuz, liste sırası ve hamle aynı kaldığında dolum tekrarlanır.

Dörtlü denemesi için soldan üçüncü sütunda, alttan üçüncü sıradaki marulu sağa sürükle. Varsayılan havuz ve sabit seed 42 ile sırayla limon, marul, limon ve havuç gelir. Sabit seed 15 ile dört marul gelir.

Dolum animasyonunu kontrol etmek için sabit seed 43 ile önizlemeyi yeniden başlat. İlk hamlede soldan dördüncü sütunda, alttan üçüncü sıradaki patlıcanı sola sürükle. Üçüncü sütuna sırasıyla domates, limon, patlıcan ve marul girmeli. Taşlar düşerken görünüşleri değişmemeli. Yerleştiklerinde bu sırayı aşağıdan yukarıya doğru kontrol et. **Log Last Refill** atanan sprite adını gösterdiği için ekranda çizilen ürünleri de ayrıca kontrol et.

`BoardResolver.Refill` boşlukları bir kez doldurur. `RefillPlayback` her `TileSpawn` kaydındaki giriş hücresini ve sıra numarasını kullanır. `FallMotion` mevcut ve yeni taşlara aynı ivme ve sekmeyi uygular. `BoardView` boş hücrelerin görsel nesnelerini yeniden kullanır. Tahta biçimindeki `SpriteMask` yalnızca giriş sırasında görünmesi gereken kısımları gösterir.

Önizleme dolum bitince bekler. Yeni eşleşmeler oluşabilir. Otomatik zincirleme çözümleme bir sonraki adımdır. **Test Runner > EditMode** içinde `RefillPlaybackTests` ve `GameplayAssetTests` gruplarını çalıştırabilirsin.

## 12. Düşüş animasyonu

`Scenes/Gameplay.unity` sahnesini aç ve Play'e bas. **Gameplay > Swap Animator > Gravity** altında iki ayar var.

| Ayar | Varsayılan | Etkisi |
|---|---|---|
| One Cell Seconds | 0,15 | Taşın bir hücre düşme süresi. Hareketi yavaş izlemek için 0,5 deneyebilirsin. |
| Bounce Height | 0,08 | Sekmenin hücre yüksekliğine oranı. 0 sekmeyi kapatır. |

1. **Sol alt köşedeki limonu sağa sürükle.** Soldan ikinci sütunda üç limon temizlenir. Üstlerindeki beş taş birlikte üçer hücre düşer ve hafifçe seker. Ardından sütunun üstündeki üç boş hücreye yeni taşlar girer.
2. **Gameplay > Game Bootstrap > ⋮ > Restart Swap Preview** ile yeniden başlat. Üst sırada soldan ikinci marulu aşağı sürükle. En üstteki üç domates temizlenir. Üstlerinde taş olmadığı için düşüş olmaz.
3. Yeniden başlat ve sol alttaki limon hamlesini yavaş çekimde dene. Düşüş sırasında Game penceresinin oranını değiştir. Taşlar aynı sütunda kalmalı. Hareket sırasında yeniden başlatırsan tüm taşlar ilk konumlarına dönmeli.

`BoardView.FinishClear` temizlenen taşların görsellerini kaldırır. Ardından `SwapPlayback.BeginGravity` bir kez `BoardResolver.ApplyGravity` çağırır. Core tahtayı günceller ve her düşüş için başlangıç ve hedef hücrelerini içeren bir `TileFall` kaydı döndürür.

`GravityPlayback` tüm taşlar için aynı ivmeyi kullanır. Düşüş süresi, tek hücre süresiyle mesafenin karekökünün çarpımıdır. Dört hücrelik düşüş, tek hücrelik düşüşün iki katı sürer. İnişte üstteki taşın konumu alttaki taşın sekmesini sınırlar.

`BoardView` hareketi tahtanın yerel koordinatlarında oynatır. Hareket bitince taş referanslarını alttan üste günceller. Böylece bir taşın çıktığı hücreye üstündeki taş yerleşebilir. Düşüşten sonra dolum başlar.

Otomatik kontroller için **Test Runner > EditMode > GravityPlaybackTests** grubunu açabilirsin.

## 11. Eşleşen taşların temizlenmesi

1. `Scenes/Gameplay.unity` sahnesini aç ve Play'e bas. **Gameplay > Swap Animator > Clear Duration** temizleme süresini saniye cinsinden belirler. Varsayılan değer 0,24 saniye. Hareketi yavaşça incelemek için Play modunda 1 saniyeyi deneyebilirsin.
2. Sol üstteki domatesi sağa sürükle. Geçersiz takasta taşlar geri dönmeli ve hiçbir hücre boşalmamalı.
3. Üst sırada soldan ikinci marulu aşağı sürükle. Takas tamamlanınca ilk üç domates birlikte büyüyüp küçülerek kaybolmalı. Marul ikinci sırada kalmalı. Turkuaz vurgu kalkmalı ve üstteki üç hücreye yeni taşlar girmeli.
4. **Gameplay > Game Bootstrap > ⋮ > Restart Swap Preview** ile yeniden başlat. Aynı hamleyi tekrarla ve bu kez taşlar küçülürken yeniden başlat. Tüm taşlar ilk ölçek ve konumlarına dönmeli.

`BoardView.FinishSwap` taşları yerlerine oturtur. Ardından `SwapPlayback.BeginClear`, `BoardResolver.ClearMatches` ile eşleşmeleri bir kez temizler. Core'daki hücreler o anda boşalır. `ClearResult` silinen taşların koordinatlarını ve toplanan miktarları saklar. Gelecekte efektler için de bu koordinatlar kullanılabilir.

`ClearPlayback` bütün taşlar için tek bir ölçek katsayısı hesaplar. Sürenin ilk %30'unda taşlar başlangıç boyutunun %116'sına ulaşır. Kalan sürede sıfıra küçülürler. `BoardView` sonunda ilgili sprite'ları kaldırır ve nesnelerin ölçeğini geri yükler. Ardından düşüş aşaması başlar.

Otomatik kontroller için **Test Runner > EditMode > ClearPlaybackTests** grubunu çalıştırabilirsin.

## 10. Takas animasyonu

`Scenes/Gameplay.unity` sahnesinde Play'e bas. **Gameplay > Swap Animator > Seconds Per Leg** tek yönün süresini saniye cinsinden ayarlar. Varsayılan değer 0,16 saniyedir. Geçersiz hamlede gidiş ve dönüş toplam 0,32 saniye sürer. Her hamle başladığı andaki süreyi kullanır.

1. Sol üstteki domatesi sağa sürükle. İki taş birbirinin yerine gider. Dönüşte hücreler kırmızı görünür. Taşlar yerlerine oturunca tekrar hamle yapabilirsin.
2. Üst sırada soldan ikinci marulu aşağı sürükle. Taşlar yer değiştirir. Eşleşen üç domatesin zemini temizleme süresince turkuaz olur.
3. **Gameplay > Game Bootstrap > ⋮ > Restart Swap Preview** ile tekrar başlat. Play modunda süreyi 1 saniyeye çıkar. Geçersiz bir takas sırasında başka taşlara dokun. İkinci bir hamle başlamamalı.
4. Hareket sürerken Game penceresinin oranını değiştir. Taşlar tahtayla birlikte ölçeklenmeli. Bir sonraki denemede hareketin ortasında **Restart Swap Preview** seç. Taşlar hücrelerin merkezine dönmeli, eski animasyon devam etmemeli.

`SwapPlayback` hamle başına bir kez `SwapResolver.TrySwap` çağırır. Core geçerli hamleyi hemen uygular ve geçersiz hamleyi geri alır. `SwapAnimator` her karede geçen süreyi iletir. Hızlanıp yavaşlayan hareket için Smoothstep eğrisi kullanılır. İki taş kısa ve karşılıklı yaylar çizer. `BoardView` konumları sabit hücre merkezlerinden hesaplar ve başarılı takasın sonunda taş nesnelerinin hücre referanslarını değiştirir.

**Test Runner > EditMode > SwapPlaybackTests** içinde hareket, geri dönüş, giriş kilidi ve uzun kare süreleri için kontroller bulunur.

## 9. Taş seçimi ve takas önizlemesi

`Scenes/Gameplay.unity` sahnesinde Play'e bas. Marul denemelerinde üst sırada soldan ikinci taşı kullan.

| Deneme | Beklenen sonuç |
|---|---|
| Üst sıradaki marula dokun, sonra aynı marula tekrar dokun | Zemin önce sarı olur, sonra eski rengine döner. |
| Bir taş seç, ardından uzak bir taşa veya tahta dışına dokun | Seçim uzak taşa geçer veya tahta dışında iptal olur. |
| Sol üstteki domatesi sağa sürükle ve bırak | İki hücre kısa süre kırmızı olur. Taşlar ilk konumlarına geri döner. |
| Üst sıradaki marula, ardından hemen altındaki domatese dokun | Üstteki ilk üç domates vurgulanır ve temizlenir. |
| **Gameplay > Game Bootstrap** bileşeninin üç nokta menüsünden **Restart Swap Preview** seç | Play modunda başlangıç düzeni geri gelir. |
| Aynı marulu aşağı sürükleyip bırak | İki dokunuşla aynı sonuç alınır. |

`InputController` Unity Input System üzerinden fare veya dokunma konumunu alır. `BoardFitter` bu konumu tahtanın yerel koordinatlarına çevirir. Ekran yerleşimi hareket sırasında değişirse sürükleme iptal edilir.

`BoardGesture` hücre kenarının %35'inden kısa hareketleri dokunma olarak yorumlar. Uzun sürükleme tek bir komşuyu hedefler. Çapraza yakın sürüklemeler iptal edilir. Geçerlilik kararını `SwapResolver` verir. `BoardView` başarılı takasta yalnızca iki taşın görselini günceller.

Bu prototipte ilk geçerli takastan sonra girdi kilitlenir. Otomatik kontroller için **Test Runner > EditMode > BoardGestureTests** grubunu çalıştırabilirsin.

## 8. Gameplay sahnesi

1. `Scenes/Gameplay.unity` sahnesini aç. **Gameplay** nesnesindeki **Game Bootstrap** bileşeninde `Prototype01` seçili. Düzeni `Content/Boards/Prototype01` üzerinden inceleyebilirsin. Inspector'da ilk satır tahtanın en üstüdür. Her satır aynı uzunlukta olmalı. Boş referans, oynanabilir boş hücre bırakır.
2. **Play** ile **Game** görünümüne geç. Çerçevenin içinde 8×8 taş görünür. Üst sıranın ilk üç taşı domates, marul, domates olmalı. İkinci sıradaki domatesle marulu takas etmek geçerli bir hamledir. Bu düzeni `GameplayAssetTests` kontrol ediyor.
3. **Hierarchy > Board** altında bir taşı seç. Play'den çıkmadan Game görünümünü 9:16, 1:1 ve 16:9 oranlarına getir. Seçim ve taşların sırası korunmalı. Tüm çerçeve görünmeli ve hücreler kare kalmalı.

`GameBootstrap` her oturuma bir `BoardState` oluşturur. `BoardView` malzeme kimliklerini sprite'larla eşler. Zemin ve taş aynı yerel koordinatta iki ayrı nesnedir. Böylece düşüş sırasında yalnız taş hareket edebilir. Yeni bir malzeme için **Board View > Tiles** listesine malzeme ve sprite ikilisini ekle.

`BoardFitter` tam ekran ortografik kamerada güvenli alan veya pencere değiştiğinde tek bir kök nesneyi konumlandırır ve ölçekler. `BoardFitTests` dikey, kare ve yatay alanları kapsar. Katlanabilir cihazlarda menteşenin örttüğü bölgeleri, Android'in uygulamayı yeniden oluşturduğu durumları ve gerçek cihaz geçişlerini ayrıca test edeceğiz.

## 7. Boşlukları doldurma (Refill)

**Match Kitchen > Match Playground** içinde **Dolum örneği** düğmesine bas. **Yeni taşlar** alanında seed değerini 42, marul ve domates ağırlıklarını 1 yap. **Boşlukları doldur** ile beş taş üretilir. **Dolum öncesi** ve **Şimdiki tahta** arasında geçiş yaparak eski taşların yerinde kaldığını görebilirsin.

| Seed | Marul ve domates ağırlıkları | Üretilen 5 taş | Dolumdan sonra eşleşen toplam taş |
|---|---|---|---|
| 42 | 1 ve 1 | 3 marul, 2 domates | 7 |
| 42 | 3 ve 1 | 4 marul, 1 domates | 8 |

Her satır için **Dolum örneği** ile baştan başla. Eski taşlar da eşleşmeye katılabildiği için eşleşen taş sayısı yeni taş sayısını aşabilir. Yeni taşta +, eşleşen taşta ✓ görünür. İkisi aynı hücredeyse ✓ önceliklidir. Taşın üstüne gelerek giriş hücresini, hedefini ve sırasını görebilirsin.

### Bir dolum nasıl işler?

1. `BoardResolver.GetRefillStatus` havada taş varsa önce yerçekimi gerektiğini bildirir. Tahta doluysa işlem rastgele sayı tüketmez.
2. `BoardResolver.Refill` sütunları soldan sağa, her sütundaki açık bölümleri aşağıdan yukarıya gezer. Kapalı hücreler giriş noktalarını ayırır. Her bölümün en alttaki boşluğu önce dolar.
3. `IngredientPool` sıralı ve pozitif tamsayı ağırlıklarını kullanır. Ağırlıklar 3 ve 1 ise her çekilişte marul olasılığı %75, domates olasılığı %25 olur. Tek bir dolumda kesin adet garantisi yoktur.
4. `TileSpawn` malzeme kimliğini, bölümün en üst oynanabilir hücresini (`EntryCell`), giriş sırasını (`QueueIndex`, kodda 0'dan başlar) ve hedefi (`To`) taşır. Animasyon için başlangıç, giriş hücresinin üst kenarıdır. Örnekte orta sütunun alt bölümü (2, 1), üst bölümü (2, 4) hücresinden beslenir.
5. Dolum hamle harcamaz. Yeni eşleşmeler önizlemede işaretlenir. **Eşleşmeleri temizle** ile bir sonraki adımı elle başlatabilirsin. Başlangıç tahtası üretimi ve otomatik zincirler ayrı aşamalardır.

`SeededRandomSource` her denemede bir kez oluşturulur. Aynı örneği açmak veya seed değerini değiştirmek diziyi başa alır. Ardışık dolumlar aynı diziden devam eder. Ağırlıkları değiştirmek diziyi başa almaz. Tam tekrar için aynı başlangıç, hamleler, malzeme sırası, ağırlıklar, seed ve algoritma sürümü (`splitmix64-v1`) gerekir.

Test Runner'da **EditMode > RefillTests** grubunu açabilirsin.

## 6. Yerçekimi (Gravity)

**Match Kitchen > Match Playground** penceresinden **Yerçekimi** örneğini aç, ardından **Yerçekimini uygula** düğmesine bas. Play Mode gerekmez.

| Taş | İlk konum | Son konum |
|---|---|---|
| Soldaki domates | (0, 3) | (0, 0) |
| Soldaki marul | (0, 4) | (0, 1) |
| Ortadaki marul | (2, 1) | (2, 0) |
| Ortadaki domates | (2, 4) | (2, 3) |

Sol alttaki hücre (0, 0). Solda domates ve marul sıralarını korur. Ortada (2, 2) kapalı olduğu için domates hemen üstünde durur. Alttaki boşluğu yalnız o bölümdeki taşlar doldurabilir.

**Düşüş öncesi** ve **Şimdiki tahta** arasında geçiş yap. Şimdiki tahtada taşın üzerine geldiğinde düşüşün başlangıç ve bitiş koordinatlarını görebilirsin. Aşağı ok düşen taşı, onay işareti eşleşen taşı gösterir. İkisi birden geçerliyse eşleşme işareti önceliklidir.

**T oluştur** örneğinde ortadaki domatesi üstündeki marulla değiştir. **Eşleşmeleri temizle** ile beş marulu kaldır. **Yerçekimini uygula** ile domates (2, 3) konumundan (2, 0) konumuna iner. Sayaç 1 kalır. Üstteki boşluklar yeniden doldurma aşamasına kadar açık kalır.

**Boş tahta** örneğinde alt soldan başlayarak sağ yukarı doğru çapraz üç domates çiz. Yerçekimi üçünü alt sırada buluşturur. Yeni üçlü işaretlenir ve **Eşleşmeleri temizle** düğmesi açılır.

`BoardResolver.ApplyGravity(board)` sütunları soldan sağa, her sütunu alttan üste bir kez tarar. `nextRow` sıradaki taşın yerleşeceği en alçak boş satırdır. Kapalı hücreye gelince bir üst satırdan devam eder. Her hareket eden taş için bir `TileFall` kaydı döner. `IngredientId`, `From` ve `To` animasyonun ihtiyaç duyacağı veriyi taşır. Sabit taşlar kayıt üretmez.

Test Runner içinde **EditMode > GravityTests** grubunu açabilirsin.

## 5. Eşleşmeleri temizleme (Clear)

**Match Kitchen > Match Playground** penceresinde **T oluştur** örneğini aç. Ortadaki domatesi ve hemen üstündeki marulu seç. Beş marul işaretlenir. **Eşleşmeleri temizle** ile bu beş taşı kaldır. Domates yerinde kalır, altındaki hücreler boşalır. Geçerli takas sayısı 1 kalır.

**Temizleme öncesi** ile kaldırılan taşları tekrar görebilirsin. Bu salt okunur önizleme tahtayı değiştirmez. **Şimdiki tahta** ile denemeye dön. Düzeni değiştirmek, yeni bir örnek açmak veya geçerli bir takas yapmak son karşılaştırmayı kapatır.

| Deneme | Beklenen sonuç |
|---|---|
| Çift üçlü örneğinde ortadaki domatesi üstündeki marulla değiştir ve temizle | 3 marul ve 3 domates aynı adımda toplanır. |
| Kesişim örneğini doğrudan temizle | Ortadaki domates bir kez sayılır. Toplam 9 domates kaldırılır. |
| Kesinti örneğini aç veya temizlenmiş tahtaya bak | Eşleşme yokken temizleme düğmesi devre dışıdır. |

`BoardResolver.ClearMatches(board)` güncel tahtadaki bütün eşleşmeleri bulur. Tarama bittikten sonra her eşleşen hücrede `RemoveTile` çağırır. Bu sırayla, bir üçlü temizlenirken kesişen diğer üçlüyü kaybetmeyiz.

- `ClearResult.Tiles` her kaldırılan taşın konumunu ve malzeme kimliğini saklar. Önizleme bu bilgiyi kullanır.
- `ClearResult.Collected` o adımın malzeme sayılarını tutar. İleride sipariş dağıtıcısı bu bilgiyi alacak. Sonraki adıma malzeme devredilmez.

Temizleme ve yerçekimi ayrı düğmelerle çalışır. Düşüşü görmek için temizlemeden sonra **Yerçekimini uygula** düğmesine bas. Test Runner içinde **EditMode > ClearTests** grubunu açabilirsin.

## 4. Komşu taşları değiştirme

**Match Kitchen > Match Playground** içinde **Takas örneği** düğmesine bas. Play Mode gerekmez. İki taşı sırayla seç. Aynı taşa ikinci kez tıklamak seçimi kaldırır.

| Deneme | Beklenen sonuç |
|---|---|
| Ortadaki domatesi ve solundaki marulu seç | Yeni üçlü oluşmaz. İki taş da eski konumundadır ve sayaç 0 kalır. |
| Aynı tahtada ortadaki domatesi ve hemen üstündeki marulu seç | Orta sırada üç marul işaretlenir. Sayaç 1 olur. |
| **Çift üçlü** örneğinde aynı dikey takası yap | Üç domates ve üç marul işaretlenir. Tek hamle yapılmıştır. |
| **T oluştur** örneğinde aynı dikey takası yap | İki üçlünün ortak taşı bir defa sayılır. Beş taş işaretlenir. |

Örnek seçmek tahtayı ve sayacı sıfırlar. **Düzenle** ile kendi dizilimini kurup **Takas** moduna geçebilirsin. Kapalı veya boş hücreler bu modda seçilemez.

1. `SwapResolver.TrySwap` sınırları, yatay/dikey komşuluğu ve her iki hücrede farklı taşlar bulunduğunu kontrol eder.
2. `BoardState.ExchangeTiles` iki taşı geçici olarak değiştirir. `MatchFinder.Find` yeni düzeni tarar.
3. Değişen iki hücreden en az biri eşleşiyorsa takas kalır. Başka yerdeki bir üçlü tek başına yeterli değildir. Başarısız denemede `finally` bloğu ilk düzeni geri getirir.
4. `SwapResult` kabul durumunu, ret nedenini ve başarı halinde tahtadaki tüm eşleşen hücreleri verir. Önceden oluşturduğun diğer üçlüler de bu toplamda görünür.

Sayaç yalnızca bu deneme penceresinde yapılan başarılı takasları sayar. Bölümün hamle bütçesi ileride oturum tarafından yönetilecek. Taşlar henüz otomatik temizlenmez. Test Runner'da **EditMode > SwapTests** grubunu çalıştırabilirsin.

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

Recipe Playground bir eğitim/debug aracıdır. Derleme veya domain reload sonrası deneme sıfırlanabilir. **Yeni deneme** ile yeniden başlatılır.
