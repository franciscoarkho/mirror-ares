USE AresBDQA
GO


CREATE NONCLUSTERED INDEX [_dta_index_Muestra_idGuia_] ON [dbo].[Muestra]
(
	[idGuia] ASC
)
INCLUDE([idMuestra],[horaSalidaPlanta],[horaInicioDescrga],[numeroMuestra],[tAmbiente],[tHormigon],[tipoCompactacion],[tipoProbeta],[asentamiento],[aditivo],[curadoEnObra],[ColocadoEn],[TaguaCiba],[numeroCiba],[muestreadoPor],[horaLlegada],[horaSalida],[mixero],[responsableObra],[muestraSeExtraeA],[NumeroCono],[NumeroTermometro],[NumeroVibra],[NumeroSonda],[idLab],[fechaMuestra],[horaMuestra],[nivelConfianza],[NumeroFlexometro],[observaciones],[observacionConfirmacion],[numeroCertificado],[linkToCertificado],[uploadCertif],[lastUpdate],[solicitante],[cantidadMuestras]) WITH (SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF) ON [PRIMARY]


GO

-------------------------------------------------

CREATE STATISTICS [_dta_stat_1_] ON [dbo].[GuiaDespacho]([idObra], [idGuia])

GO


