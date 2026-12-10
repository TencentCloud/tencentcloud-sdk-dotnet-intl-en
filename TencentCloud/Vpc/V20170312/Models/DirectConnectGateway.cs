/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class DirectConnectGateway : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Direct Connect `ID`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirectConnectGatewayId")]
        public string DirectConnectGatewayId{ get; set; }

        /// <summary>
        /// Direct Connect gateway name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirectConnectGatewayName")]
        public string DirectConnectGatewayName{ get; set; }

        /// <summary>
        /// The `ID` of the `VPC` instance associated with the Direct Connect gateway.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// The associated network type:
        /// <li>`VPC` - VPC</li>
        /// <li>`CCN` - CCN</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkType")]
        public string NetworkType{ get; set; }

        /// <summary>
        /// The `ID` of the associated network instance:
        /// <li>When the NetworkType is `VPC`, this value is the VPC instance `ID`</li>
        /// <li>When the NetworkType is `CCN`, this value is the CCN instance `ID`</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInstanceId")]
        public string NetworkInstanceId{ get; set; }

        /// <summary>
        /// Gateway type:
        /// <li>NORMAL - Standard type. Note: CCN only supports the standard type</li>
        /// <li>NAT - NAT type</li>
        /// NAT type supports network address switch configuration. After the type is confirmed, it cannot be modified. A VPC can create one NAT-type Direct Connect gateway and one non-NAT-type Direct Connect gateway
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayType")]
        public string GatewayType{ get; set; }

        /// <summary>
        /// Creation Time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Direct Connect gateway IP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirectConnectGatewayIp")]
        public string DirectConnectGatewayIp{ get; set; }

        /// <summary>
        /// The `ID` of the `CCN` instance associated with the Direct Connect gateway.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnId")]
        public string CcnId{ get; set; }

        /// <summary>
        /// The route-learning type of the CCN:
        /// <li>`BGP` - Automatic learning.</li>
        /// <li>`STATIC` - Static, that is, user-configured.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnRouteType")]
        public string CcnRouteType{ get; set; }

        /// <summary>
        /// Whether BGP is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableBGP")]
        public bool? EnableBGP{ get; set; }

        /// <summary>
        /// Whether to enable BGP's `community` attribute. Valid values: enable, disable
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableBGPCommunity")]
        public bool? EnableBGPCommunity{ get; set; }

        /// <summary>
        /// ID of the NAT gateway bound.
        /// Note: this field may return `null`, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatGatewayId")]
        public string NatGatewayId{ get; set; }

        /// <summary>
        /// Whether the direct connect gateway supports the VXLAN architecture.
        /// Note: this field may return `null`, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VXLANSupport")]
        public bool?[] VXLANSupport{ get; set; }

        /// <summary>
        /// CCN route publishing mode. Valid values: `standard` and `exquisite`.
        /// Note: this field may return `null`, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModeType")]
        public string ModeType{ get; set; }

        /// <summary>
        /// Whether the direct connect gateway is for an edge zone.
        /// Note: this field may return `null`, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalZone")]
        public bool? LocalZone{ get; set; }

        /// <summary>
        /// Availability zone where the direct connect gateway resides.
        /// Note: this field may return `null`, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// The status of gateway traffic monitoring
        /// 0: disable
        /// 1: enable
        /// Note: this field may return `null`, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableFlowDetails")]
        public ulong? EnableFlowDetails{ get; set; }

        /// <summary>
        /// The last time when the gateway traffic monitoring is enabled/disabled
        /// Note: this field may return `null`, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowDetailsUpdateTime")]
        public string FlowDetailsUpdateTime{ get; set; }

        /// <summary>
        /// Whether gateway traffic monitoring is supported
        /// 0: No
        /// 1: Yes
        /// Note: this field may return `null`, indicating that no valid values can be found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewAfc")]
        public ulong? NewAfc{ get; set; }

        /// <summary>
        /// Direct connect gateway access network types:
        /// <li>`VXLAN` - VXLAN type.</li>
        /// <li>`MPLS` - MPLS type.</li>
        /// <li>`Hybrid` - Hybrid type.</li>
        /// Note: this field may return `null`, indicating that no valid values can be found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessNetworkType")]
        public string AccessNetworkType{ get; set; }

        /// <summary>
        /// AZ list of direct connect gateway with cross-AZ placement groups
        /// Note: this field may return `null`, indicating that no valid values can be found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HaZoneList")]
        public string[] HaZoneList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DirectConnectGatewayId", this.DirectConnectGatewayId);
            this.SetParamSimple(map, prefix + "DirectConnectGatewayName", this.DirectConnectGatewayName);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "NetworkType", this.NetworkType);
            this.SetParamSimple(map, prefix + "NetworkInstanceId", this.NetworkInstanceId);
            this.SetParamSimple(map, prefix + "GatewayType", this.GatewayType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "DirectConnectGatewayIp", this.DirectConnectGatewayIp);
            this.SetParamSimple(map, prefix + "CcnId", this.CcnId);
            this.SetParamSimple(map, prefix + "CcnRouteType", this.CcnRouteType);
            this.SetParamSimple(map, prefix + "EnableBGP", this.EnableBGP);
            this.SetParamSimple(map, prefix + "EnableBGPCommunity", this.EnableBGPCommunity);
            this.SetParamSimple(map, prefix + "NatGatewayId", this.NatGatewayId);
            this.SetParamArraySimple(map, prefix + "VXLANSupport.", this.VXLANSupport);
            this.SetParamSimple(map, prefix + "ModeType", this.ModeType);
            this.SetParamSimple(map, prefix + "LocalZone", this.LocalZone);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "EnableFlowDetails", this.EnableFlowDetails);
            this.SetParamSimple(map, prefix + "FlowDetailsUpdateTime", this.FlowDetailsUpdateTime);
            this.SetParamSimple(map, prefix + "NewAfc", this.NewAfc);
            this.SetParamSimple(map, prefix + "AccessNetworkType", this.AccessNetworkType);
            this.SetParamArraySimple(map, prefix + "HaZoneList.", this.HaZoneList);
        }
    }
}

