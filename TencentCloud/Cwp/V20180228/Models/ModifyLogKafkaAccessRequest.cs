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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class ModifyLogKafkaAccessRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance name, e.g. CWPP test environment
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaEnvName")]
        public string KafkaEnvName{ get; set; }

        /// <summary>
        /// Instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaId")]
        public string KafkaId{ get; set; }

        /// <summary>
        /// Access method. 1 - public network domain name access; 2 - support environment access
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public ulong? AccessType{ get; set; }

        /// <summary>
        /// Access address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessAddr")]
        public string AccessAddr{ get; set; }

        /// <summary>
        /// Username
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// 0 - without password; 1 - with password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasPwd")]
        public ulong? HasPwd{ get; set; }

        /// <summary>
        /// Log shipping type configuration details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliverTypeDetails")]
        public DeliverTypeDetails[] DeliverTypeDetails{ get; set; }

        /// <summary>
        /// Kafka version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InsVersion")]
        public string InsVersion{ get; set; }

        /// <summary>
        /// Region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Availability zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Az")]
        public string Az{ get; set; }

        /// <summary>
        /// vpcid address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// Subnet ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// Shipping status. 1 - healthy; 2 - alarm; 3 - abnormal
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliverStatus")]
        public long? DeliverStatus{ get; set; }

        /// <summary>
        /// Peak bandwidth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandWidth")]
        public long? BandWidth{ get; set; }

        /// <summary>
        /// Disk capacity
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// Password, AES encryption
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pwd")]
        public string Pwd{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KafkaEnvName", this.KafkaEnvName);
            this.SetParamSimple(map, prefix + "KafkaId", this.KafkaId);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "AccessAddr", this.AccessAddr);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "HasPwd", this.HasPwd);
            this.SetParamArrayObj(map, prefix + "DeliverTypeDetails.", this.DeliverTypeDetails);
            this.SetParamSimple(map, prefix + "InsVersion", this.InsVersion);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Az", this.Az);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "DeliverStatus", this.DeliverStatus);
            this.SetParamSimple(map, prefix + "BandWidth", this.BandWidth);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "Pwd", this.Pwd);
        }
    }
}

