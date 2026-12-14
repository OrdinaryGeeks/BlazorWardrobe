# Wardrobe (Blazor WebAssembly PWA)

Photograph your clothes, piece outfits together on a model, and plan what to wear on a calendar.

- **Closet** (`/`) – take or upload a photo, pick a category (Hat, Top, Outerwear, Dress, Bottom, Shoes, Accessory), save.
- **Mirror** (`/mirror`) – tap items per category to layer them on the human model; save named outfits.
- **Outfit** (`/outfit`) – monthly calendar; pick a day and assign a saved outfit (with an optional note).

## Run

```
dotnet run
```

On a phone, open the site and use "Add to Home Screen" to install it. The Closet photo picker opens the rear camera.
To reach it from a phone on your Wi-Fi network, run `dotnet run --urls http://0.0.0.0:5000`. Note that the camera
and install features require HTTPS on anything other than localhost.

Data is stored in the browser's localStorage. Photos are downscaled to 480×640 JPEG so the closet fits.
Photos on a plain white background look best on the model.
