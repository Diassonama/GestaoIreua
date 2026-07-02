SELECT TOP (1000) [Id]
      ,[ComunidadeId]
      ,[TipoEstruturaId]
      ,[Nome]
      ,[IsActive]
      ,[DataCriacao]
      ,[Bairro]
      ,[MunicipioId]
      ,[NomeLider]
      ,[Rua]
      ,[Credencial]
      ,[NumeroEstimadoFieis]
      ,[ResponsavelProvincial]
      ,[ResponsavelMunicipal]
      ,[ResponsavelLocal]
  FROM [db_abc40d_ireuadb].[dbo].[EstruturasIgreja]

  DELETE FROM [db_abc40d_ireuadb].[dbo].[EstruturasIgreja] WHERE Id = 82

select * FROM [db_abc40d_ireuadb].[dbo].[EstruturasIgreja] WHERE comunidadeId= 1
select * from  DocumentosEmitidos WHERE EstruturaIgrejaId = 1
  DELETE DocumentosEmitidos WHERE EstruturaIgrejaId = 1

  delete TRANSACOESFINANCEIRAS WHERE DocumentoEmitidoId = 7