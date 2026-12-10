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

namespace TencentCloud.Trabbit.V20230418.Models
{
    using System.Collections.Generic;

    public class RabbitMQServerlessInstance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Instance name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Instance version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceVersion")]
        public string InstanceVersion{ get; set; }

        /// <summary>
        /// Instance status. 0 indicates creating in progress. 1 indicates normal. 2 indicates isolated. 3 indicates terminated. 4 indicates exception. 5 indicates delivery failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// MaxTPS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTps")]
        public long? MaxTps{ get; set; }

        /// <summary>
        /// MaxBandwidth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxBandWidth")]
        public long? MaxBandWidth{ get; set; }

        /// <summary>
        /// Expiration time of the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public ulong? ExpireTime{ get; set; }

        /// <summary>
        /// Auto-renewal flag. 0 indicates the default status (If the default status is not configured, manual renewal is enabled), 1 indicates auto-renewal, and 2 indicates explicitly no auto-renewal (configured by the user).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public ulong? AutoRenewFlag{ get; set; }

        /// <summary>
        /// 0: Postpaid, 1: Prepaid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public ulong? PayMode{ get; set; }

        /// <summary>
        /// Remarks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// Cluster specifications
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecName")]
        public string SpecName{ get; set; }

        /// <summary>
        /// Exception information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceptionInformation")]
        public string ExceptionInformation{ get; set; }

        /// <summary>
        /// Public network access point.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicAccessEndpoint")]
        public string PublicAccessEndpoint{ get; set; }

        /// <summary>
        /// The virtual private cloud (vpc) network access point.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vpcs")]
        public RabbitMQServerlessEndpoint[] Vpcs{ get; set; }

        /// <summary>
        /// Instance status. 0 indicates creating in progress. 1 indicates normal. 2 indicates isolated. 3 indicates terminated. 4 indicates exception. 5 indicates delivery failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterStatus")]
        public long? ClusterStatus{ get; set; }

        /// <summary>
        /// Specifies the cluster type: 1.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public ulong? InstanceType{ get; set; }

        /// <summary>
        /// Expiration time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// For compatibility with the managed version, the fixed value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeCount")]
        public long? NodeCount{ get; set; }

        /// <summary>
        /// For compatibility with the managed version, the fixed value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxStorage")]
        public long? MaxStorage{ get; set; }

        /// <summary>
        /// Isolation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolatedTime")]
        public ulong? IsolatedTime{ get; set; }

        /// <summary>
        /// Serverless Extension Fields
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerlessExt")]
        public string ServerlessExt{ get; set; }

        /// <summary>
        /// Instance tag list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public RabbitMQServerlessTag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceVersion", this.InstanceVersion);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "MaxTps", this.MaxTps);
            this.SetParamSimple(map, prefix + "MaxBandWidth", this.MaxBandWidth);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "SpecName", this.SpecName);
            this.SetParamSimple(map, prefix + "ExceptionInformation", this.ExceptionInformation);
            this.SetParamSimple(map, prefix + "PublicAccessEndpoint", this.PublicAccessEndpoint);
            this.SetParamArrayObj(map, prefix + "Vpcs.", this.Vpcs);
            this.SetParamSimple(map, prefix + "ClusterStatus", this.ClusterStatus);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "NodeCount", this.NodeCount);
            this.SetParamSimple(map, prefix + "MaxStorage", this.MaxStorage);
            this.SetParamSimple(map, prefix + "IsolatedTime", this.IsolatedTime);
            this.SetParamSimple(map, prefix + "ServerlessExt", this.ServerlessExt);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

