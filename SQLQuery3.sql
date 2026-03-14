-- 1. PERMITIR inserção manual
SET IDENTITY_INSERT Contatos ON;

-- 2. Criar tabela temporária
SELECT 
    ROW_NUMBER() OVER (ORDER BY Id) AS NovoId,
    Nome,
    Email,
    Celular,
    Ativo
INTO #TempContatos
FROM Contatos;

-- 3. Apagar contatos
DELETE FROM Contatos;

-- 4. Inserir com novos IDs
INSERT INTO Contatos (Id, Nome, Email, Celular, Ativo)
SELECT NovoId, Nome, Email, Celular, Ativo
FROM #TempContatos;

-- 5. BLOQUEAR inserção manual
SET IDENTITY_INSERT Contatos OFF;

-- 6. Resetar contador
DECLARE @MaxId INT;
SELECT @MaxId = ISNULL(MAX(Id), 0) FROM Contatos;
DBCC CHECKIDENT('Contatos', RESEED, @MaxId);

-- 7. Verificar resultado (opcional)
SELECT Id, Nome, Email, Celular FROM Contatos ORDER BY Id;  -- Sem Ativo aqui

-- 8. Limpar tabela temporária
DROP TABLE #TempContatos;