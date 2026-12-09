using ErronkaAPI;
using ErronkaAPI.Responses;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);


// Konexio-katea appsettings.json-etik hartu eta NHibernateHelper-i pasa

NHibernateHelper.KonexioKatea = builder.Configuration.GetConnectionString("Konexioa");


// Datu-basearen eskema: Update (falta dena gehitu), Create (DROP + CREATE), Scripta edo Ezer.

// LEHENENGO SessionFactory erabili baino lehen ezarri behar da.

NHibernateHelper.Modua = EskemaModua.Update;

builder.Services.AddControllers()

.ConfigureApiBehaviorOptions(options =>

{

    // Balidazio erroren bat badago ([Required], [Range]...), ApiError formatuan itzuli

    options.InvalidModelStateResponseFactory = context =>

    {

        var erroreak = context.ModelState

        .Where(e => e.Value.Errors.Count > 0)

        .SelectMany(e => e.Value.Errors.Select(x => $"{e.Key}: {x.ErrorMessage}"));


        return new BadRequestObjectResult(ApiError.Create(

        400, "VALIDATION_ERROR", "Datuak ez dira egokiak",

        string.Join(" | ", erroreak)));

    };

});


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();


var app = builder.Build();


// Espero ez den errore bat badago (adib. datu-basea ez dago eskuragarri)

app.UseExceptionHandler(errorApp =>

{

    errorApp.Run(async context =>

    {

        // Errorea APIaren kontsolan ikusteko (bestela ez genuke jakingo zer gertatu den)

        var salbuespena = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        if (salbuespena != null)

            Console.WriteLine(salbuespena);


        context.Response.StatusCode = 500;

        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(ApiError.Create(

        500, "SERVER_ERROR", "Espero ez zen akats bat gertatu da zerbitzarian",

        "Espero ez zen akats bat gertatu da"));

    });

});


// Gorputzik gabeko bestelako erroreak (ruta ez da existitzen, metodoa ez da onartzen...)

app.UseStatusCodePages(async ctx =>

{

    var res = ctx.HttpContext.Response;

    res.ContentType = "application/json";


    var (type, message) = res.StatusCode switch

    {

        401 => ("UNAUTHORIZED", "Ez da autentikatu"),

        403 => ("FORBIDDEN", "Baimenik gabe"),

        404 => ("NOT_FOUND", "Ruta ez da aurkitu"),

        405 => ("METHOD_NOT_ALLOWED", "Metodoa ez da onartzen"),

        _ => ("ERROR", "Error")

    };


    await res.WriteAsJsonAsync(ApiError.Create(res.StatusCode, type, message));

});


app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();


// SessionFactory-a hasieratu abiaraztean: Update moduan, taula ez badago hemen sortzen da (SchemaUpdate)

_ = NHibernateHelper.SessionFactory;


app.Run();