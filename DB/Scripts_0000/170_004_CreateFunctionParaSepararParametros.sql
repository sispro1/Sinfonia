-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-11-25
-- Description:	Funcion para separar parametros
-- =============================================

CREATE FUNCTION dbo.funcListToTableString(@list as varchar(8000), @delim as varchar(10))
RETURNS @listTable table(
  Value nvarchar(12)
  )
AS
BEGIN
    --Declare helper to identify the position of the delim
    DECLARE @DelimPosition INT
    
    --Prime the loop, with an initial check for the delim
    SET @DelimPosition = CHARINDEX(@delim, @list)

    --Loop through, until we no longer find the delimiter
    WHILE @DelimPosition > 0
    BEGIN
        --Add the item to the table
        INSERT INTO @listTable(Value)
            VALUES(CAST(RTRIM(LEFT(@list, @DelimPosition - 1)) AS nvarchar(12)))
    
        --Remove the entry from the List
        SET @list = right(@list, len(@list) - @DelimPosition)

        --Perform position comparison
        SET @DelimPosition = CHARINDEX(@delim, @list)
    END

    --If we still have an entry, add it to the list
    IF len(@list) > 0
        insert into @listTable(Value)
        values(CAST(RTRIM(@list) AS nvarchar(12)))

  RETURN
END
GO