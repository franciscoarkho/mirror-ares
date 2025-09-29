/****** Object:  StoredProcedure [dbo].[spAresGetDatosResultados]    Script Date: 09-04-2020 12:26:39 ******/
SET QUOTED_IDENTIFIER ON
USE [AresBDQA]
GO
/*Agrega 2 nuevas columnas a la estructura actual*/
alter table dbo.Muestra add [solicitante] varchar(50) null;
alter table dbo.Muestra add [cantidadMuestras] int null;
go

update [dbo].[Muestra] set [cantidadMuestras] = 0 where [cantidadMuestras] is null;

alter table dbo.Muestra alter column [cantidadMuestras] int not null;

ALTER TABLE [dbo].[Muestra] ADD  CONSTRAINT [cantidadMuestras_constr]  DEFAULT ((0)) FOR [cantidadMuestras]

GO

ALTER procedure [dbo].[spAresGetDatosResultados]
@datos AS [dbo].[ARES_datosGuiaType] readonly
AS
Begin

	delete from [SQLTICQA02-V].[CmdSeriesQACmd].[dbo].[forAresReport]
	INSERT [SQLTICQA02-V].[CmdSeriesQA].[dbo].[forAresReport] select *,'' from @datos;
	
	EXEC [SQLTICQA02-V].[CmdSeriesQA].[dbo].[spAresGetDatosResultados_v2]
END


GO

Create procedure [dbo].[spPutHormigon]
	@item_code as nvarchar(max)
	,@descr as nvarchar(max)
	,@tipo_Hormigon as nvarchar(50)
	,@resistencia as nvarchar(50)
	,@nivelConfianza as nvarchar(50)
	,@tamanno_Maximo as nvarchar(50)
	,@cono as nvarchar(50)
	,@edad as nvarchar(50)
	,@tipoColocacion as nvarchar(50)
	,@idHormigon int output
as
INSERT INTO [dbo].[Hormigon]
           ([item_code]
           ,[descr]
           ,[tipo_Hormigon]
           ,[resistencia]
           ,[nivelConfianza]
           ,[tamanno_Maximo]
           ,[cono]
           ,[edad]
           ,[tipoColocacion])
     VALUES
           ( @item_code 
			,@descr 
			,@tipo_Hormigon
			,@resistencia
			,@nivelConfianza
			,@tamanno_Maximo
			,@cono
			,@edad
			,@tipoColocacion);

select @idHormigon = @@IDENTITY;


GO
ALTER PROCEDURE [dbo].[spPutMuestra]
	
           @horaInicioDescrga varchar(10),
           @numeroMuestra int,
           @tAmbiente decimal(18,2),
           @tHormigon decimal(18,2),
           @tipoCompactacion nvarchar(30),
           @tipoProbeta nvarchar(30),
           @asentamiento nvarchar(30),
           @aditivo nvarchar(30),
           @curadoEnObra nvarchar(30),
           @ColocadoEn nvarchar(30),
           @TaguaCiba decimal(18,2),
           @numeroCiba int,
		   @muestreadoPor nvarchar(50),
           @horaLlegada nvarchar(10),
           @horaSalida nvarchar(10),
           @mixero bit,
           @responsableObra bit,
           @muestraSeExtraeA int,
           @NumeroCono nvarchar(40),
           @NumeroTermometro nvarchar(40),
           @NumeroVibra nvarchar(40),
           @NumeroSonda nvarchar(40),
           @idLab int,
           @numeroGuia int,
           @fechaMuestra datetime,
           @horaMuestra nvarchar(10),
		   --@nivelConfianza int,
           @NumeroFlexometro nvarchar(50),
           @observaciones nvarchar(max),
		   @fechaGuia datetime,
		   --@observacionConfirmacion nvarchar(max),
           --@numeroCertificado nvarchar(50),
           @linkToCertificado nvarchar(max),
           --@uploadCertif bit
		   @solicitante varchar(50) = Null,
		   @cantidadMuestras int = 0

AS
--buscar el id de guía con el número de guía 
DECLARE @idGuia AS int
	SET @idGuia =(SELECT [idGuia]
	FROM [dbo].[GuiaDespacho]
	WHERE [numeroGuia]= @numeroGuia
	AND [fecha]=@fechaGuia )
	--select @idGuia as ID_GUIA

--buscar si la muestra existe

DECLARE @cont INT

	SET  @cont = (SELECT count ([numeroMuestra])
	FROM [dbo].[Muestra]
	WHERE [numeroMuestra]=@numeroMuestra
	AND[idLab]=@idLab)

	IF @cont != 0
	BEGIN
--buscar si hay probetas en la muestra
	DECLARE @idMuestra int

	SET @idMuestra =(SELECT [idMuestra]
	FROM [dbo].[Muestra]
	WHERE [numeroMuestra]=  @numeroMuestra
	AND[idLab]=@idLab)
--eliminar probeta
	Delete From Probeta Where idMuestra = @idMuestra

--actualiza campos
	update [dbo].[Muestra] 
	set fechaMuestra = @fechaMuestra, horaMuestra = @horaMuestra, horaInicioDescrga = @horaInicioDescrga, numeroMuestra = @numeroMuestra,
		tAmbiente = @tAmbiente, tHormigon = @tHormigon, tipoCompactacion = @tipoCompactacion, tipoProbeta = @tipoProbeta, asentamiento = @asentamiento, 
		curadoEnObra = @curadoEnObra, linkToCertificado = @linkToCertificado, solicitante = @solicitante, cantidadMuestras = @cantidadMuestras
	WHERE idMuestra = @idMuestra

	END

IF @cont = 0
BEGIN
	
	INSERT INTO [dbo].[Muestra]
			([horaInicioDescrga]
           ,[numeroMuestra]
           ,[tAmbiente]
           ,[tHormigon]
           ,[tipoCompactacion]
           ,[tipoProbeta]
           ,[asentamiento]
           ,[aditivo]
           ,[curadoEnObra]
           ,[ColocadoEn]
           ,[TaguaCiba]
           ,[numeroCiba]
           ,[muestreadoPor]
           ,[horaLlegada]
           ,[horaSalida]
           ,[mixero]
           ,[responsableObra]
           ,[muestraSeExtraeA]
           ,[NumeroCono]
           ,[NumeroTermometro]
           ,[NumeroVibra]
           ,[NumeroSonda]
           ,[idLab]
           ,[idGuia]
           ,[fechaMuestra]
           ,[horaMuestra]
           --,[nivelConfianza]
           ,[NumeroFlexometro]
           ,[observaciones]
		   ,[linkToCertificado]
		   ,[solicitante]
		   ,[cantidadMuestras])
	 VALUES(
           @horaInicioDescrga ,
           @numeroMuestra,
           @tAmbiente ,
           @tHormigon ,
           @tipoCompactacion,
           @tipoProbeta,
           @asentamiento,
           @aditivo ,
           @curadoEnObra,
           @ColocadoEn,
           @TaguaCiba,
           @numeroCiba,
		   @muestreadoPor,
           @horaLlegada ,
           @horaSalida,
           @mixero,
           @responsableObra,
           @muestraSeExtraeA,
           @NumeroCono ,
           @NumeroTermometro ,
           @NumeroVibra ,
           @NumeroSonda,
           @idLab,
           @idGuia,
           @fechaMuestra,
           @horaMuestra,
		   --@nivelConfianza,
           @NumeroFlexometro,
           @observaciones,
           --@observacionConfirmacion,
           --@numeroCertificado,
           @linkToCertificado,
           --@uploadCertif)
		   @solicitante,
		   @cantidadMuestras)
END

