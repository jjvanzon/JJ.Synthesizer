namespace JJ.Business.Synthesizer.Wishes.OperandWishes;

public class FluentOperandList : IList<FlowNode>
{
    private readonly FlowNode _parent;
    private readonly OperandList _underlyingList;

    internal FluentOperandList(FlowNode parent)
    {
        _parent = parent.NotNull();
        _underlyingList = new OperandList(parent.UnderlyingOutlet);
    }
    
    public int Count => _underlyingList.Count;
        
    public FlowNode this[int index]
    {
        get
        {
            Outlet outlet = _underlyingList[index].NotNull();
            return _parent._[outlet];
        }
        set => _underlyingList[index] = value.NotNull().UnderlyingOutlet;
    }
        
    public int  IndexOf (           FlowNode item) => _underlyingList.IndexOf(item.NotNull().UnderlyingOutlet);
    public bool Contains(           FlowNode item) => _underlyingList.Contains(item.NotNull().UnderlyingOutlet);
    public void Add     (           FlowNode item) => _underlyingList.Add(item.NotNull().UnderlyingOutlet);
    public void Insert  (int index, FlowNode item) => _underlyingList.Insert(index, item.NotNull().UnderlyingOutlet);
    public bool Remove  (           FlowNode item) => _underlyingList.Remove(item.NotNull().UnderlyingOutlet);
    public void RemoveAt(int index               ) => _underlyingList.RemoveAt(index);
    public void Clear()                            => _underlyingList.Clear();
    public bool IsReadOnly                         => _underlyingList.IsReadOnly;
        
    public void CopyTo(FlowNode[] array, int arrayIndex)
    {
        ThrowIfNull(array);
        ThrowIf(arrayIndex < 0);
        if (array.Length - arrayIndex < _underlyingList.Count) throw new ArgumentException("The number of elements in the source OperandList is greater than the available space from arrayIndex to the end of the destination array.");
            
        for (int i = 0; i < _underlyingList.Count; i++)
        {
            Outlet outlet = _underlyingList[i].NotNull();
            FlowNode flowNode = _parent[outlet];
            array[arrayIndex + i] = flowNode;
        }
    }
        
    public IEnumerator<FlowNode> GetEnumerator()
    {
        return _underlyingList.Where(FilledIn) // (Some legacy operands like PhaseStart, Level and Origin don't get filled in for FlowNodes.)
                              .Select(outlet => _parent[outlet.NotNull()]) // Convert each Outlet to FlowNode
                              .GetEnumerator();
    }
        
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}