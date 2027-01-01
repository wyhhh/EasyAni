using EasyAniLib;

partial class AniCore
{
    // 整条Chain公有的数据，必须通过Header访问，
    // 而不是每个元素单独访问：
    internal struct HeaderCommon
    {
        // 所谓node list，就是指把链表元素装进list中，方便通过下标找到对应
        // 的元素：
        internal RefList<AniCore> nodeList;

        // 在字段时构造使用：
        internal HeaderCommon(int _) => nodeList = new(NodeListCap);

        // 在Reset时调用，注意Clear只是简单的置0：
        internal void Reset() => nodeList.Clear();
    } 
}