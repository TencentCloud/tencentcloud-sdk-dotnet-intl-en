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

    public class ModifyRabbitMQServerlessInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Cluster name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// Remarks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// Whether trace is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceFlag")]
        public bool? TraceFlag{ get; set; }

        /// <summary>
        /// Traffic throttling production consumption ratio
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendReceiveRatio")]
        public float? SendReceiveRatio{ get; set; }

        /// <summary>
        /// Specifies whether to delete all tags. Default value: false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteAllTags")]
        public bool? DeleteAllTags{ get; set; }

        /// <summary>
        /// Modified instance tag list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTags")]
        public RabbitMQServerlessTag[] InstanceTags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "TraceFlag", this.TraceFlag);
            this.SetParamSimple(map, prefix + "SendReceiveRatio", this.SendReceiveRatio);
            this.SetParamSimple(map, prefix + "DeleteAllTags", this.DeleteAllTags);
            this.SetParamArrayObj(map, prefix + "InstanceTags.", this.InstanceTags);
        }
    }
}

