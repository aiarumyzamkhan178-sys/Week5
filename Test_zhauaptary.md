# Бақылау тесті
1. Ә — Аутентификация пайдаланушыны растайды, авторизация оның құқықтарын тексереді.
2. А — UserManager<TUser>.
3. Ә — [Authorize].
4. А — SignInManager<TUser>.
5. А — Microsoft.AspNetCore.Identity.EntityFrameworkCore.
6. Ә — await userManager.AddToRoleAsync(user, "Student").
7. Ә — [Authorize(Roles = "Admin")].
8. А — [ValidateAntiForgeryToken].
9. А — dotnet ef database update.
10. Ә — Қолжетімділікке тыйым салынады.

# Рефлексия
1. Жасырын өрісті пайдаланушы өзгерте алады. Сондықтан рөлді сервер тағайындайды: жаңа пайдаланушы тек Student рөлін алады.
2. Жоқ. Батырма жасырылса да, тікелей HTTP сұрауын жіберуге болады. Серверде [Authorize(Roles = "Admin")] міндетті.
3. ModelState.IsValid арқылы енгізілген деректер тексеріледі. IdentityResult.Errors қателері ModelState.AddModelError арқылы формаға беріледі, ал ILogger журналға қате кодтарын жазады. Құпиясөз журналға жазылмайды. Нақты іске қосқаннан кейін терминалдағы журнал мен формадағы қатені салыстыру қажет.
