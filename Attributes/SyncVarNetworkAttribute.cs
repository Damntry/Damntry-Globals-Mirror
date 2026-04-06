using System;

namespace Damntry.UtilsMirror.Attributes;


[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SyncVarNetworkAttribute : Attribute {

	public SyncVarNetworkAttribute() {}

}