# 19:10

**19:10**, terk edilmiş bir alışveriş merkezinde geçen, PS1 döneminden esinlenen retro görselliğe sahip bir psikolojik korku ve bulmaca oyunudur.

*RetroOyun tarafından Unity ile geliştirilmektedir.*

<p align="center">
  <img src="screenshots/ana-menu.webp" alt="19:10 ana menüsü" width="850">
</p>


## Oyun Hakkında

Kendinizi sessizliğe gömülmüş, iki katlı ve terk edilmiş bir alışveriş merkezinde bulursunuz. Bulunduğunuz yer yabancı görünse de bazı ayrıntılar garip biçimde tanıdıktır. Mağazaları ve karanlık koridorları keşfettikçe geçmişinize uzanan ipuçlarıyla karşılaşırsınız.

Çıkışa ulaşmak için birbiriyle bağlantılı **8 bulmacayı** çözmeniz gerekir. Her bulmaca, çıkış kapısının bir parçasını ortaya çıkarırken hikâyenin başka bir yönünü aydınlatır.

**19:10 olmadan çıkabilecek misiniz?**

## Özellikler

- **PS1 esintili atmosfer:** Düşük poligonlu ortamlar, retro dokular, loş ışıklar ve korku odaklı ses tasarımı.
- **8 bağlantılı bulmaca:** AVM'nin farklı mağazalarını ve bölümlerini keşfederek ilerleme.
- **Çevresel hikâye anlatımı:** Notlar, fotoğraflar, konuşmalar ve anı sekansları.
- **Parça parça oluşan çıkış kapısı:** Tamamlanan her bulmaca, kapının yeni bir parçasını açığa çıkarır.
- **Zamana karşı final:** Hikâyenin son bölümünde geri sayım baskısı.
- **İki farklı son:** Finaldeki seçimleriniz ve zamanlamanız sonucu belirler.

## Oyundan Görüntüler

| AVM Yemek Alanı | AVM Koridoru |
| :---: | :---: |
| ![AVM yemek alanı](screenshots/yemek-alani.webp) | ![AVM koridoru](screenshots/avm-koridoru.webp) |

<p align="center">
  <img src="screenshots/guvenlik-odasi.webp" alt="Güvenlik odası" width="750">
</p>

## Kontroller

| İşlem | Tuş |
| --- | --- |
| Hareket | `W` `A` `S` `D` |
| Etrafa bakma | Fare |
| Etkileşim | `E` |
| Notları ve panelleri kapatma | `Esc` |

Bazı bulmacalarda ekrandaki düğmeler ve sürükle-bırak işlemleri için fare kullanılır.

## Kullanılan Teknolojiler

- **Unity 6**
- **C#**
- **Unity Input System**
- **TextMeshPro**
- **Unity Video Player**

## Proje Yapısı

Oyun; ana menü, AVM ve iki farklı final için ayrı Unity sahneleri kullanır:

```text
Assets/
└── Scenes/
    ├── MainMenu
    ├── Mall_Main
    ├── GoodEnding
    └── BadEnding
```

Bulmaca ilerleyişi merkezî bir sistemle takip edilir. Etkileşimler, anı sekansları, çıkış kapısı ve final sayacı ise bağımsız bileşenlerle yönetilir.

## Projeyi Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:

   ```bash
   git clone https://github.com/beratbicen161/19-10.git
   ```

2. **Unity Hub** uygulamasını açın ve **Add project from disk** seçeneğini kullanın.
3. Klonladığınız proje klasörünü seçin.
4. Projeyi uyumlu bir **Unity 6** sürümüyle açın.
5. `Assets/Scenes` içindeki `MainMenu` sahnesini açıp **Play** düğmesine basın.

> **Not:** Kullanılan bazı üçüncü taraf modellerin, görsellerin veya diğer varlıkların kendi lisans koşulları olabilir. İlgili kaynakların lisanslarını ayrıca kontrol edin.

## Geliştirme Durumu

**Oynanabilir — son düzenlemeler devam ediyor.**

Sekiz bulmaca, iyi ve kötü son koşulları ve final sahneleri oluşturulmuştur. Kalan çalışmalar menü düzenlemeleri, genel testler ve küçük iyileştirmelere odaklanmaktadır.

## Geliştirici

**Proje:** BeTeGames  
**Oyun:** 19:10  
**Oyun motoru:** Unity

---

*Bazı kapılar çıkışa, bazıları geçmişe açılır.*
