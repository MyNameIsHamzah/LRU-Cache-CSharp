using LruCache.Core;

namespace TestProject1;

public class LruCacheTests
{
    [Fact]
    public void Get_Returns_Value()
    {
        //Arrange 
        LruCache<string, int>  lruCache = new LruCache<string, int>(1);
        
        //Act
        lruCache.Put("A", 1);
        var value = lruCache.Get("A");
        
        //Assert
        Assert.Equal(1, value);
    }

    [Fact]
    public void TryGet_Miss_Returns_False()
    {
        //Arrange
        LruCache<string, int> lruCache = new LruCache<string, int>(1);
        
        //Act
        var result = lruCache.TryGet("A", out var value);
        
        //Assert
        Assert.Equal(0, value);
        Assert.False(result);  
    }

    [Fact]
    public void Update_Existing_Value_Does_Not_Increase_Count_And_Updates_Value()
    {
          //Arrange
          LruCache<string, int> lruCache = new LruCache<string, int>(2);
          
          //Act
          lruCache.Put("A", 1);
          lruCache.Put("A", 11);
          var value = lruCache.Get("A");
          
          //Assert
          Assert.Equal(11, value);
          Assert.Equal(1, lruCache.ReturnSize());
    }

    [Fact]
    public void Get_Refreshes_LruList_As_Expected()
    {
        //Arrange
        LruCache<string, int> lruCache = new LruCache<string, int>(2);

        //Act
        lruCache.Put("A", 1);
        lruCache.Put("B", 2);
        lruCache.Get("A");
        lruCache.Put("C", 3);
        
        //Assert
        var b = lruCache.TryGet("B", out var value);
        Assert.Equal(0, value);
        Assert.False(b);
        
        var a= lruCache.TryGet("A", out var value2);
        Assert.Equal(1, value2);
        Assert.True(a);
        
        var c = lruCache.TryGet("C", out var value3);
        Assert.Equal(3, value3);
        Assert.True(c);
    }

    [Fact]
    public void Eviction_Order_Without_Refresh()
    {
        //Arrange
        LruCache<string, int> lruCache = new LruCache<string, int>(2);

        //Act
        lruCache.Put("A", 1);
        lruCache.Put("B", 2);
        lruCache.Put("C", 3);
        
        //Assert
        var a =lruCache.TryGet("A", out var value);
        Assert.Equal(0, value);
        Assert.False(a);
        
        var b = lruCache.TryGet("B", out var value2);
        Assert.Equal(2, value2);
        Assert.True(b);
        
        var c = lruCache.TryGet("C", out var value3);
        Assert.Equal(3, value3);
        Assert.True(c);
    }

    [Fact]
    public void Remove_Works()
    {
        //Arrange
        LruCache<string, int> lruCache = new LruCache<string, int>(2);
        
        //Act
        lruCache.Put("A", 1);
        
        //Assert
        var aPrev = lruCache.TryGet("A", out var value);
        Assert.Equal(1, value);
        Assert.True(aPrev);
        
        lruCache.Remove("A");
        var aPost = lruCache.TryGet("A", out var value2);
        Assert.Equal(0, value2);
        Assert.False(aPost);
    }

    [Fact]
    public void Capacity_Guard_Throws_Exception_When_Capacity_Is_Zero()
    {
        //Arrange, Act and assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new LruCache<string, int>(0));
    }

    [Fact]
    public void Updating_Existing_Key_Value_Pair_Refreshes_Recency()
    {
        //Arrange
        LruCache<string, int> lruCache = new LruCache<string, int>(2);
        lruCache.Put("A", 1);
        lruCache.Put("B", 2);
        
        //Assert
        var preMru = lruCache.GetMru();
        Assert.Equal("B", preMru?.Value.Key); //B should be most recently used
        lruCache.Put("A", 99);
        
        var newMru = lruCache.GetMru();
        Assert.Equal("A", newMru?.Value.Key); // A should be most recently used
        
        lruCache.Put("C", 3);

        var b = lruCache.TryGet("B", out var value);
        Assert.False(b);
        Assert.Equal(0, value);
        
        var c = lruCache.TryGet("C", out var value2);
        Assert.True(c);
        Assert.Equal(3, value2);
        
        var a = lruCache.TryGet("A", out var value3);
        Assert.True(a);
        Assert.Equal(99, value3);
    }
}