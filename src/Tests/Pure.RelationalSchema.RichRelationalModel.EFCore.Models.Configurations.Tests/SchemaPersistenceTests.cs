using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Bool;
using Pure.Primitives.Number;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record SchemaPersistenceTests : IDisposable
{
    private const int RandomRuns = 100;

    private readonly SqliteConnection _connection;

    private readonly IGuid _intTypeId = new Guid();

    private readonly IGuid _textTypeId = new Guid();

    private readonly IGuid _uuidTypeId = new Guid();

    private readonly IGuid _schemaId = new Guid();

    private readonly IGuid _usersId = new Guid();

    private readonly IGuid _ordersId = new Guid();

    private readonly IGuid _userNameId = new Guid();

    private readonly IGuid _orderIdId = new Guid();

    private readonly IGuid _indexId = new Guid();

    private readonly IGuid _foreignKeyId = new Guid();

    public SchemaPersistenceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        using SchemaDbContext context = new SchemaDbContext(_connection);
        _ = context.Database.EnsureCreated();
        Seed(context);
    }

    [Fact]
    public void TableColumnsKeepPositionOrder()
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        TableEFCoreModel users = context
            .Set<TableEFCoreModel>()
            .Include(table => table.ColumnsNavigation)
            .AsEnumerable()
            .Single(table => table.Id.GuidValue == _usersId.GuidValue);
        Assert.Equal(
            ["Id", "Region", "Name"],
            users.Columns.Select(column => column.Name.TextValue)
        );
    }

    [Fact]
    public void ColumnsKeepTheirType()
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        TableEFCoreModel users = context
            .Set<TableEFCoreModel>()
            .Include(table => table.ColumnsNavigation)
                .ThenInclude(column => column.TypeNavigation)
            .AsEnumerable()
            .Single(table => table.Id.GuidValue == _usersId.GuidValue);
        Assert.Equal(
            ["int", "text", "text"],
            users.Columns.Select(column => column.Type.Name.TextValue)
        );
    }

    [Fact]
    public void IndexColumnsKeepPositionOrder()
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        IndexEFCoreModel index = context
            .Set<IndexEFCoreModel>()
            .Include(index => index.ColumnsNavigation)
                .ThenInclude(column => column.ColumnNavigation)
            .AsEnumerable()
            .Single(index => index.Id.GuidValue == _indexId.GuidValue);
        Assert.Equal(
            ["Region", "Id"],
            index.Columns.Select(column => column.Name.TextValue)
        );
    }

    [Fact]
    public void ForeignKeyKeepsReferencingColumnsInPositionOrder()
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        ForeignKeyEFCoreModel foreignKey = LoadForeignKey(context, _foreignKeyId);
        Assert.Equal(
            ["UserId", "Region"],
            foreignKey.ReferencingColumns.Select(column => column.Name.TextValue)
        );
    }

    [Fact]
    public void ForeignKeyKeepsReferencedColumnsInPositionOrder()
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        ForeignKeyEFCoreModel foreignKey = LoadForeignKey(context, _foreignKeyId);
        Assert.Equal(
            ["Id", "Region"],
            foreignKey.ReferencedColumns.Select(column => column.Name.TextValue)
        );
    }

    [Fact]
    public void RandomIndexesKeepColumnOrder()
    {
        for (int run = 0; run < RandomRuns; run++)
        {
            IGuid schemaId = new Guid();
            IGuid tableId = new Guid();
            IGuid indexId = new Guid();
            int columnsCount = RandomNumberGenerator.GetInt32(1, 9);
            int[] order = ShuffledPositions(columnsCount);
            int indexColumnsCount = RandomNumberGenerator.GetInt32(1, columnsCount + 1);
            using (SchemaDbContext context = new SchemaDbContext(_connection))
            {
                ColumnTypeEFCoreModel type = LoadType(context, _intTypeId);
                ColumnEFCoreModel[] columns = Columns(tableId, "c", columnsCount, type);
                IndexEFCoreModel index = new IndexEFCoreModel(
                    indexId,
                    tableId,
                    new False(),
                    Shuffled(
                        Enumerable
                            .Range(0, indexColumnsCount)
                            .Select(position => new IndexColumnEFCoreModel(
                                indexId,
                                new Int(position),
                                columns[order[position]].Id,
                                columns[order[position]]
                            ))
                    )
                );
                _ = context.Add(
                    new SchemaEFCoreModel(
                        schemaId,
                        new String($"schema{run}"),
                        [
                            new TableEFCoreModel(
                                tableId,
                                schemaId,
                                new String("table"),
                                Shuffled(columns),
                                [index]
                            ),
                        ],
                        []
                    )
                );
                _ = context.SaveChanges();
            }
            using (SchemaDbContext context = new SchemaDbContext(_connection))
            {
                IndexEFCoreModel index = context
                    .Set<IndexEFCoreModel>()
                    .Include(index => index.ColumnsNavigation)
                        .ThenInclude(column => column.ColumnNavigation)
                    .AsEnumerable()
                    .Single(index => index.Id.GuidValue == indexId.GuidValue);
                Assert.Equal(
                    order.Take(indexColumnsCount).Select(position => $"c{position}"),
                    index.Columns.Select(column => column.Name.TextValue)
                );
            }
        }
    }

    [Fact]
    public void RandomCompositeForeignKeysKeepColumnPairs()
    {
        for (int run = 0; run < RandomRuns; run++)
        {
            IGuid schemaId = new Guid();
            IGuid referencingTableId = new Guid();
            IGuid referencedTableId = new Guid();
            IGuid foreignKeyId = new Guid();
            int count = RandomNumberGenerator.GetInt32(1, 9);
            int[] referencingOrder = ShuffledPositions(count);
            int[] referencedOrder = ShuffledPositions(count);
            using (SchemaDbContext context = new SchemaDbContext(_connection))
            {
                ColumnTypeEFCoreModel type = LoadType(context, _intTypeId);
                ColumnEFCoreModel[] referencing = Columns(
                    referencingTableId,
                    "referencing",
                    count,
                    type
                );
                ColumnEFCoreModel[] referenced = Columns(
                    referencedTableId,
                    "referenced",
                    count,
                    type
                );
                TableEFCoreModel referencingTable = new TableEFCoreModel(
                    referencingTableId,
                    schemaId,
                    new String("referencing"),
                    Shuffled(referencing),
                    []
                );
                TableEFCoreModel referencedTable = new TableEFCoreModel(
                    referencedTableId,
                    schemaId,
                    new String("referenced"),
                    Shuffled(referenced),
                    []
                );
                ForeignKeyEFCoreModel foreignKey = new ForeignKeyEFCoreModel(
                    foreignKeyId,
                    schemaId,
                    referencingTableId,
                    referencingTable,
                    referencedTableId,
                    referencedTable,
                    Shuffled(
                        Enumerable
                            .Range(0, count)
                            .Select(position => new ForeignKeyColumnEFCoreModel(
                                foreignKeyId,
                                new Int(position),
                                referencing[referencingOrder[position]].Id,
                                referencing[referencingOrder[position]],
                                referenced[referencedOrder[position]].Id,
                                referenced[referencedOrder[position]]
                            ))
                    )
                );
                List<ForeignKeyEFCoreModel> foreignKeys = [foreignKey];
                _ = context.Add(
                    new SchemaEFCoreModel(
                        schemaId,
                        new String($"schema{run}"),
                        [referencingTable, referencedTable],
                        foreignKeys
                    )
                );
                _ = context.SaveChanges();
            }
            using (SchemaDbContext context = new SchemaDbContext(_connection))
            {
                ForeignKeyEFCoreModel foreignKey = LoadForeignKey(context, foreignKeyId);
                Assert.Equal(
                    referencingOrder.Select(position => $"referencing{position}"),
                    foreignKey.ReferencingColumns.Select(column => column.Name.TextValue)
                );
                Assert.Equal(
                    referencedOrder.Select(position => $"referenced{position}"),
                    foreignKey.ReferencedColumns.Select(column => column.Name.TextValue)
                );
            }
        }
    }

    [Fact]
    public void DuplicateColumnPositionInTableIsRejected()
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        _ = context.Add(
            new ColumnEFCoreModel(
                new Guid(),
                _usersId,
                new Int(2),
                new String("Duplicate"),
                _textTypeId
            )
        );
        AssertUniquePositionViolation(context, nameof(ColumnEFCoreModel));
    }

    [Fact]
    public void FreeColumnPositionInTableIsAccepted()
    {
        using (SchemaDbContext context = new SchemaDbContext(_connection))
        {
            _ = context.Add(
                new ColumnEFCoreModel(
                    new Guid(),
                    _usersId,
                    new Int(3),
                    new String("Email"),
                    _textTypeId
                )
            );
            _ = context.SaveChanges();
        }
        Assert.Equal(7, Count<ColumnEFCoreModel>());
    }

    [Fact]
    public void DuplicateIndexColumnPositionIsRejected()
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        _ = context.Add(new IndexColumnEFCoreModel(_indexId, new Int(0), _userNameId));
        AssertUniquePositionViolation(context, nameof(IndexColumnEFCoreModel));
    }

    [Fact]
    public void FreeIndexColumnPositionIsAccepted()
    {
        using (SchemaDbContext context = new SchemaDbContext(_connection))
        {
            _ = context.Add(
                new IndexColumnEFCoreModel(_indexId, new Int(2), _userNameId)
            );
            _ = context.SaveChanges();
        }
        Assert.Equal(3, Count<IndexColumnEFCoreModel>());
    }

    [Fact]
    public void DuplicateForeignKeyColumnPositionIsRejected()
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        _ = context.Add(
            new ForeignKeyColumnEFCoreModel(
                _foreignKeyId,
                new Int(0),
                _orderIdId,
                _userNameId
            )
        );
        AssertUniquePositionViolation(context, nameof(ForeignKeyColumnEFCoreModel));
    }

    [Fact]
    public void FreeForeignKeyColumnPositionIsAccepted()
    {
        using (SchemaDbContext context = new SchemaDbContext(_connection))
        {
            _ = context.Add(
                new ForeignKeyColumnEFCoreModel(
                    _foreignKeyId,
                    new Int(2),
                    _orderIdId,
                    _userNameId
                )
            );
            _ = context.SaveChanges();
        }
        Assert.Equal(3, Count<ForeignKeyColumnEFCoreModel>());
    }

    [Fact]
    public void UsedColumnTypeCannotBeDeleted()
    {
        using (SchemaDbContext context = new SchemaDbContext(_connection))
        {
            _ = context.Remove(LoadType(context, _intTypeId));
            DbUpdateException exception = Assert.Throws<DbUpdateException>(() =>
                context.SaveChanges()
            );
            Assert.Contains(
                "FOREIGN KEY constraint failed",
                exception.InnerException!.Message,
                StringComparison.Ordinal
            );
        }
        Assert.Equal(3, Count<ColumnTypeEFCoreModel>());
        Assert.Equal(6, Count<ColumnEFCoreModel>());
        Assert.Equal(2, Count<IndexColumnEFCoreModel>());
        Assert.Equal(2, Count<ForeignKeyColumnEFCoreModel>());
    }

    [Fact]
    public void UnusedColumnTypeCanBeDeleted()
    {
        using (SchemaDbContext context = new SchemaDbContext(_connection))
        {
            _ = context.Remove(LoadType(context, _uuidTypeId));
            _ = context.SaveChanges();
        }
        Assert.Equal(2, Count<ColumnTypeEFCoreModel>());
        Assert.Equal(6, Count<ColumnEFCoreModel>());
    }

    [Fact]
    public void DeletedSchemaTakesItsContentButKeepsColumnTypes()
    {
        using (SchemaDbContext context = new SchemaDbContext(_connection))
        {
            _ = context.Remove(
                context
                    .Set<SchemaEFCoreModel>()
                    .AsEnumerable()
                    .Single(schema => schema.Id.GuidValue == _schemaId.GuidValue)
            );
            _ = context.SaveChanges();
        }
        Assert.Equal(0, Count<TableEFCoreModel>());
        Assert.Equal(0, Count<ColumnEFCoreModel>());
        Assert.Equal(0, Count<IndexEFCoreModel>());
        Assert.Equal(0, Count<IndexColumnEFCoreModel>());
        Assert.Equal(0, Count<ForeignKeyEFCoreModel>());
        Assert.Equal(0, Count<ForeignKeyColumnEFCoreModel>());
        Assert.Equal(3, Count<ColumnTypeEFCoreModel>());
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    private static void AssertUniquePositionViolation(DbContext context, string table)
    {
        DbUpdateException exception = Assert.Throws<DbUpdateException>(() =>
            context.SaveChanges()
        );
        Assert.Contains(
            $"UNIQUE constraint failed: {table}.",
            exception.InnerException!.Message,
            StringComparison.Ordinal
        );
        Assert.EndsWith(
            $"{table}.Position'.",
            exception.InnerException.Message,
            StringComparison.Ordinal
        );
    }

    private static ColumnTypeEFCoreModel LoadType(SchemaDbContext context, IGuid id)
    {
        return context
            .Set<ColumnTypeEFCoreModel>()
            .AsEnumerable()
            .Single(type => type.Id.GuidValue == id.GuidValue);
    }

    private static ForeignKeyEFCoreModel LoadForeignKey(SchemaDbContext context, IGuid id)
    {
        return context
            .Set<ForeignKeyEFCoreModel>()
            .Include(foreignKey => foreignKey.ColumnsNavigation)
                .ThenInclude(column => column.ReferencingColumnNavigation)
            .Include(foreignKey => foreignKey.ColumnsNavigation)
                .ThenInclude(column => column.ReferencedColumnNavigation)
            .AsEnumerable()
            .Single(foreignKey => foreignKey.Id.GuidValue == id.GuidValue);
    }

    private static ColumnEFCoreModel[] Columns(
        IGuid tableId,
        string prefix,
        int count,
        ColumnTypeEFCoreModel type
    )
    {
        return
        [
            .. Enumerable
                .Range(0, count)
                .Select(position =>
                    Column(tableId, position, $"{prefix}{position}", type)
                ),
        ];
    }

    private static ColumnEFCoreModel Column(
        IGuid tableId,
        int position,
        string name,
        ColumnTypeEFCoreModel type
    )
    {
        return new ColumnEFCoreModel(
            new Guid(),
            tableId,
            new Int(position),
            new String(name),
            type.Id,
            type
        );
    }

    private static int[] ShuffledPositions(int count)
    {
        int[] positions = [.. Enumerable.Range(0, count)];
        RandomNumberGenerator.Shuffle(positions);
        return positions;
    }

    private static List<T> Shuffled<T>(IEnumerable<T> items)
    {
        T[] shuffled = [.. items];
        RandomNumberGenerator.Shuffle(shuffled);
        return [.. shuffled];
    }

    private int Count<T>()
        where T : class
    {
        using SchemaDbContext context = new SchemaDbContext(_connection);
        return context.Set<T>().Count();
    }

    private void Seed(SchemaDbContext context)
    {
        ColumnTypeEFCoreModel intType = new ColumnTypeEFCoreModel(
            _intTypeId,
            new String("int")
        );
        ColumnTypeEFCoreModel textType = new ColumnTypeEFCoreModel(
            _textTypeId,
            new String("text")
        );
        ColumnEFCoreModel userId = Column(_usersId, 0, "Id", intType);
        ColumnEFCoreModel userRegion = Column(_usersId, 1, "Region", textType);
        ColumnEFCoreModel userName = new ColumnEFCoreModel(
            _userNameId,
            _usersId,
            new Int(2),
            new String("Name"),
            _textTypeId,
            textType
        );
        ColumnEFCoreModel orderId = new ColumnEFCoreModel(
            _orderIdId,
            _ordersId,
            new Int(0),
            new String("Id"),
            _intTypeId,
            intType
        );
        ColumnEFCoreModel orderUserId = Column(_ordersId, 1, "UserId", intType);
        ColumnEFCoreModel orderRegion = Column(_ordersId, 2, "Region", textType);
        TableEFCoreModel users = new TableEFCoreModel(
            _usersId,
            _schemaId,
            new String("Users"),
            [userName, userRegion, userId],
            [
                new IndexEFCoreModel(
                    _indexId,
                    _usersId,
                    new True(),
                    [
                        new IndexColumnEFCoreModel(
                            _indexId,
                            new Int(1),
                            userId.Id,
                            userId
                        ),
                        new IndexColumnEFCoreModel(
                            _indexId,
                            new Int(0),
                            userRegion.Id,
                            userRegion
                        ),
                    ]
                ),
            ]
        );
        TableEFCoreModel orders = new TableEFCoreModel(
            _ordersId,
            _schemaId,
            new String("Orders"),
            [orderRegion, orderUserId, orderId],
            []
        );
        List<ForeignKeyEFCoreModel> foreignKeys =
        [
            new ForeignKeyEFCoreModel(
                _foreignKeyId,
                _schemaId,
                _ordersId,
                orders,
                _usersId,
                users,
                [
                    new ForeignKeyColumnEFCoreModel(
                        _foreignKeyId,
                        new Int(1),
                        orderRegion.Id,
                        orderRegion,
                        userRegion.Id,
                        userRegion
                    ),
                    new ForeignKeyColumnEFCoreModel(
                        _foreignKeyId,
                        new Int(0),
                        orderUserId.Id,
                        orderUserId,
                        userId.Id,
                        userId
                    ),
                ]
            ),
        ];
        _ = context.Add(new ColumnTypeEFCoreModel(_uuidTypeId, new String("uuid")));
        _ = context.Add(
            new SchemaEFCoreModel(
                _schemaId,
                new String("shop"),
                [orders, users],
                foreignKeys
            )
        );
        _ = context.SaveChanges();
    }
}
