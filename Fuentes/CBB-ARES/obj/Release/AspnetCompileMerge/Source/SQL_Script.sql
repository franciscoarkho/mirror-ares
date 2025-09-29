/****** Object:  StoredProcedure [dbo].[spAresGetDatosResultados]    Script Date: 09-04-2020 12:26:39 ******/
SET QUOTED_IDENTIFIER ON
USE [AresBDQA]
GO
/*Agrega 2 nuevas columnas a la estructura actual*/
alter table dbo.Muestra add [solicitante] varchar(50) null;
alter table dbo.Muestra add [cantidadMuestras] int null;
go

-- update [dbo].[Muestra] set [cantidadMuestras] = 0 where [cantidadMuestras] is null;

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

USE [AresBDQA]
GO
/****** Object:  StoredProcedure [dbo].[spGetInformeResultado]    Script Date: 14-04-2020 19:58:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER procedure [dbo].[spGetInformeResultado] 
	@fec1 datetime, @fec2 datetime,
	@centro varchar(5) = null,
	@hormigon nvarchar(max) = null,
	@tipo_hormigon varchar(6) = null,
	@grado varchar(3) = null,
	@nivel_confianza varchar(2) = null,
	@tamano_maximo varchar(2) = null,
	@cono varchar(2) = null,
	@cemento varchar(2) = null,
	@colocacion varchar(1) = null,
	@guia varchar(8) = null,
	@cod_obra varchar(50) = null,
	@edad varchar(2) = null,
	@usuario varchar(45) = null

--select @fec1 = '2017-04-01', @fec2= '2017-08-01'
 AS
Begin
select convert( varchar, m.fechaMuestra , 105) as fechaMuestra
    ,m.asentamiento
	,m.numeroMuestra
	,g.numeroGuia
	,g.Centro
	,g.fecha
	,o.nombreObra
	,g.codigoHormigon
	,g.nombreProducto
	,m.NumeroCono
	,m.tipoProbeta
	,o.codObra
	,g.chofer
	,m.tHormigon
	,m.linkToCertificado
	,m.tHormigon
	,m.tAmbiente
	--,'' as estado ------
	,l.razonSocial as Laboratorio
	,m.muestreadoPor
	,m.horaMuestra
	,avg(p1.densidad) as D1
	,avg(p1.resistencia) as R1
	,avg(p3.densidad) as D3
	,avg(p3.resistencia) as R3
	,cast(avg(p7.densidad) as Int) as D7
	,cast(avg(p7.resistencia) as Int) as R7
	,avg(p28_1.densidad) as D28_1
	,avg(p28_1.resistencia) as R28_1
	,avg(p28_2.densidad) as D28_2
	,avg(p28_2.resistencia) as R28_2
	,avg(p56.densidad) as D56
	,avg(p56.resistencia) as R56
	,avg(p90.densidad) as D90
	,avg(p90.resistencia) as R90
	,isNull( (select em.estado from EstadoMuestra em where idMuestra = m.idMuestra),1) as Estado
	,isNull(m.solicitante,'') as solicitante
	,isNull(m.cantidadMuestras,0) as cantidadMuestras
	
	from 
	Muestra as m 
	join GuiaDespacho g 
	  on m.idGuia = g.idGuia 
	  and m.fechaMuestra  >= @fec1
	  and m.fechaMuestra <= @fec2
	join Hormigon h 
	  --on g.nombreProducto = h.descr
	  on cast(g.codigoHormigon as int) = cast(h.item_code as int)
	  -- TODO: crear índices en las tablas Hormigón y Guía despacho, en las columnas por las cuales se hace el join
	join Obra o 
	  on o.idObra = g.idObra  
	join Laboratorio l on l.idLaboratorio = m.idLab
	left join Probeta p1 on p1.idMuestra = m.idMuestra and  p1.edadEnsayo = 1
	left join Probeta p3 on p3.idMuestra = m.idMuestra and p3.edadEnsayo = 3
	left join Probeta p7 on p7.idMuestra = m.idMuestra and p7.edadEnsayo = 7
	left join Probeta p28_1 on p28_1.idMuestra = m.idMuestra and p28_1.edadEnsayo = 28 and p28_1.numDistinctProbeta = 1
	left join Probeta p28_2 on p28_2.idMuestra = m.idMuestra and p28_2.edadEnsayo = 28 and p28_2.numDistinctProbeta = 2
	left join Probeta p56 on p56.idMuestra = m.idMuestra and p56.edadEnsayo = 56
	left join Probeta p90 on p90.idMuestra = m.idMuestra and p90.edadEnsayo = 90

	where   
	        (o.nombreObra = @cod_obra OR @cod_obra IS NULL)
			and (h.edad = @edad OR @edad IS NULL) 
            and (h.tipo_hormigon = @tipo_hormigon or @tipo_hormigon IS NULL) 
	        and (g.centro = @centro or g.centro 
			in (select cod_centro from centro_grupo where 
     		cod_grupo = iif( isnumeric(@centro) = 1, @centro, -1)) or @centro is null)                  
	        and (h.descr = @hormigon or @hormigon is null)
	-- @grado varchar(3) = null,
	        and (h.nivelConfianza = @nivel_confianza or @nivel_confianza is null)
	        and (h.tamanno_maximo = @tamano_maximo or @tamano_maximo is null)
            and (h.cono = @cono or @cono is null)
	-- @cemento varchar(2) = null,
	        and (h.tipoColocacion = @colocacion or @colocacion is null)
	        and (cast(g.numeroGuia as char(8)) = @guia or @guia is null) 
	-- @usuario varchar(45) = null


	group by m.fechaMuestra
	,m.asentamiento
	,m.numeroMuestra
	,g.numeroGuia
	,g.Centro
	,g.fecha
	,o.nombreObra
	,g.codigoHormigon
	,g.nombreProducto
	,m.NumeroCono
	,m.tipoProbeta
	,o.codObra
	,g.chofer
	,m.tHormigon
	,m.linkToCertificado
	,m.tHormigon
	,m.tAmbiente
	,l.razonSocial
	,m.muestreadoPor
	,m.horaMuestra
	,m.idMuestra
	, m.solicitante
	,m.cantidadMuestras
	order by m.fechaMuestra asc

End
Go

Create procedure [dbo].[spGetHormigon] 
	@descr as nvarchar(40)
As
begin
	select * from dbo.Hormigon where ltrim(rTrim(descr)) = ltrim(rTrim(@descr))
end
go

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

