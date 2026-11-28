# 5 апта — ASP.NET Core Identity
.NET 8, EF Core 8.0.11, SQLite (EF Core SQLite 8.0.11).

## Іске қосу
Жоба қалтасында терминал ашыңыз. Admin email мен құпиясөзін бірінші іске қосуға дейін өзіңіз таңдаңыз (кемінде 8 таңба, бас және кіші әріп, сан, арнайы таңба).
```powershell
dotnet restore
dotnet tool restore
dotnet user-secrets set "Admin:Email" "<admin-email>"
dotnet user-secrets set "Admin:Password" "<admin-password>"
dotnet ef database update
dotnet run
```
Терминалда көрсетілген localhost мекенжайын ашыңыз. SQLite файлы жергілікті жасалады. Миграция SQL операцияларымен қолмен жазылған; EF snapshot автоматты түрде жасалмаған.

## Тексеру және скриншоттар
1. /Account/Register: бос, қате, дұрыс және қайталанатын email деректерін тексеріңіз; дұрыс тіркелуді түсіріңіз.
2. /Account/Login: тіркелген пайдаланушымен кіріңіз, скриншот түсіріңіз.
3. Student: тізімді көріңіз, жою батырмасы жоқ. Браузер DevTools Console арқылы төмендегі POST сұрауын жіберіп, 403 нәтижесін түсіріңіз (өз localhost бетінде ғана).
```js
const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
fetch('/Students/Delete/1', {method:'POST', headers:{'Content-Type':'application/x-www-form-urlencoded'}, body:new URLSearchParams({__RequestVerificationToken:token})}).then(r=>console.log(r.status));
```
4. Admin: шығып, бастапқы Admin деректерімен кіріңіз. Жою батырмасын және жойылғаннан кейінгі тізімді түсіріңіз.
5. Logout: шыққан соң /Students беті Login бетіне бағытталуы тиіс.
Скриншоттарды репозиторийге қосыңыз. Құпиясөздерді, cookie және токендерді көрсетпеңіз.

## Қорытынды
Student рөлінің жою әрекетіне тікелей сұрау жіберу қаупі сервердегі [Authorize(Roles = "Admin")] арқылы шешілді. Интерфейсте батырманы жасыру қосымша шара ретінде қолданылды.
