# 🖼️ ML Görüntü İşleme Projesi

Windows Forms ile geliştirilmiş, matematiksel görüntü işleme algoritmaları kullanan bir masaüstü uygulamasıdır.

## 📋 Özellikler

- **Gri Tonlama**: RGB görüntüleri gri tonlamaya dönüştürme (Luminosity metodu)
- **Yumuşatma (Blur)**: 3x3 ortalama filtresi ile görüntü yumuşatma
- **Kenar Tespiti (Sobel)**: Sobel operatörü ile kenar bulma
- **Binary Eşikleme**: 128 eşik değeri ile siyah/beyaz ayrımı
- **Renk Tersleme**: Negatif görüntü oluşturma

## 🧮 Kullanılan Algoritmalar

| Algoritma | Formül/Açıklama |
|-----------|-----------------|
| Gri Tonlama | `Gray = 0.3R + 0.59G + 0.11B` |
| Ortalama Filtresi | 3x3 kernel ile komşu piksel ortalaması |
| Sobel | Gx ve Gy matrisleri ile gradyan hesaplama |
| Eşikleme | `Binary = Gray > 128 ? 255 : 0` |
| Tersleme | `Inverted = 255 - OriginalValue` |

## 🛠️ Teknolojiler

- **C#** - .NET Windows Forms
- **System.Drawing** - Piksel bazlı görüntü işleme
- **Bitmap Manipülasyonu** - GetPixel/SetPixel metodları

## 🚀 Kurulum

1. Visual Studio'da projeyi açın
2. Projeyi derleyin ve çalıştırın

## 📸 Kullanım

1. "Resim Yükle" ile bir görüntü seçin
2. İstediğiniz filtreyi uygulayın (Gri, Yumuşat, Kenar, Binary Eşik, Ters Çevir)
3. Filtreler zincirleme uygulanabilir
4. "Kaydet" ile sonucu dışa aktarın

## 📁 Proje Yapısı

```
MLMathImageProcess/
├── Form1.cs          # Ana form, tüm görüntü işleme algoritmaları
├── Form1.Designer.cs # Form tasarımcı dosyası
└── Program.cs        # Uygulama giriş noktası
```

## 👨‍💻 Geliştirici

Yazılım Mühendisliği 2. Sınıf - Haftalık Proje
