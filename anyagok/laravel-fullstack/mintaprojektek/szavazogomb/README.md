# Szavazógomb öt módon

Ugyanaz a szavazógomb öt fullstack megoldással, egyetlen Laravel-projektben (és egy hozzá tartozó külön frontendben). A „Laravel fullstack” sorozat 1. részének összehasonlító példája.

| Megoldás | Cím | Főbb fájlok |
|---|---|---|
| Blade | `/blade` | `resources/views/blade.blade.php` |
| Blade + Alpine.js | `/alpine` | `resources/views/alpine.blade.php`, `resources/js/alpine.js` |
| Livewire | `/livewire` | `resources/views/livewire/vote-button.blade.php` |
| Inertia + Vue | `/inertia` | `resources/js/pages/Ideas.vue`, `resources/js/app.js`, `resources/views/app.blade.php` |
| REST API + külön frontend | http://localhost:5174 | `routes/api.php`, `kulon-frontend/` |

Az első négy szerveroldali kódja egymás alatt látszik a `routes/web.php` fájlban.

## Indítás

PHP 8.4 és Node.js 22 (vagy újabb) kell hozzá.

```bash
composer install
copy .env.example .env      # Linux/macOS: cp .env.example .env
php artisan key:generate
npm install
npm run build
php artisan serve
```

Megnyitás: http://localhost:8000

A külön frontend egy második terminálban:

```bash
cd kulon-frontend
npm install
npm run dev
```

A különbség a böngésző fejlesztői eszközeinek (F12) Hálózat lapján látszik: kattintás előtt nyisd meg.

Tesztek: `php artisan test`
