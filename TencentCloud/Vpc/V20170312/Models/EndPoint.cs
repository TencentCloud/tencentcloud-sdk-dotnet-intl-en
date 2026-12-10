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

    public class EndPoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Endpoint ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointId")]
        public string EndPointId{ get; set; }

        /// <summary>
        /// The unique ID of the VPC. obtain through the API [DescribeVpcs](https://www.tencentcloud.com/document/product/215/15778?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// Subnet ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// APP ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointOwner")]
        public string EndPointOwner{ get; set; }

        /// <summary>
        /// Endpoint name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointName")]
        public string EndPointName{ get; set; }

        /// <summary>
        /// Endpoint service VPC ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceVpcId")]
        public string ServiceVpcId{ get; set; }

        /// <summary>
        /// Endpoint service VIP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceVip")]
        public string ServiceVip{ get; set; }

        /// <summary>
        /// Endpoint service ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointServiceId")]
        public string EndPointServiceId{ get; set; }

        /// <summary>
        /// Endpoint VIP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointVip")]
        public string EndPointVip{ get; set; }

        /// <summary>
        /// Endpoint status. Valid values: `ACTIVE` (available), `PENDING` (to be accepted), `ACCEPTING` (being accepted), `REJECTED` (rejected), and `FAILED` (failed).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// Creation time. format: YYYY-MM-DD HH:MM:SS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// ID list of security group instances bound with endpoints
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupSet")]
        public string[] GroupSet{ get; set; }

        /// <summary>
        /// Endpoint service name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// CDC cluster unique ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcId")]
        public string CdcId{ get; set; }

        /// <summary>
        /// Tag key-value pair.		
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public Tag[] TagSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndPointId", this.EndPointId);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "EndPointOwner", this.EndPointOwner);
            this.SetParamSimple(map, prefix + "EndPointName", this.EndPointName);
            this.SetParamSimple(map, prefix + "ServiceVpcId", this.ServiceVpcId);
            this.SetParamSimple(map, prefix + "ServiceVip", this.ServiceVip);
            this.SetParamSimple(map, prefix + "EndPointServiceId", this.EndPointServiceId);
            this.SetParamSimple(map, prefix + "EndPointVip", this.EndPointVip);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArraySimple(map, prefix + "GroupSet.", this.GroupSet);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "CdcId", this.CdcId);
            this.SetParamArrayObj(map, prefix + "TagSet.", this.TagSet);
        }
    }
}

