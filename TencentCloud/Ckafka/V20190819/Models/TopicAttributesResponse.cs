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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class TopicAttributesResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Topic ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// Specifies the unix second-level timestamp of the creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// Describes the topic remark.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Note")]
        public string Note{ get; set; }

        /// <summary>
        /// Number of partitions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionNum")]
        public long? PartitionNum{ get; set; }

        /// <summary>
        /// IP allowlist switch. 1: enabled, 0: disabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableWhiteList")]
        public long? EnableWhiteList{ get; set; }

        /// <summary>
        /// IP allowlist list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpWhiteList")]
        public string[] IpWhiteList{ get; set; }

        /// <summary>
        /// Topic configuration array
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public Config Config{ get; set; }

        /// <summary>
        /// Partition details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partitions")]
        public TopicPartitionDO[] Partitions{ get; set; }

        /// <summary>
        /// ACL preset policy switch. valid values: 1 (on); 0 (off).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableAclRule")]
        public long? EnableAclRule{ get; set; }

        /// <summary>
        /// Preset policy list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclRuleList")]
        public AclRule[] AclRuleList{ get; set; }

        /// <summary>
        /// topic throttling policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaConfig")]
        public InstanceQuotaConfigResp QuotaConfig{ get; set; }

        /// <summary>
        /// Number of replicas
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplicaNum")]
        public long? ReplicaNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Note", this.Note);
            this.SetParamSimple(map, prefix + "PartitionNum", this.PartitionNum);
            this.SetParamSimple(map, prefix + "EnableWhiteList", this.EnableWhiteList);
            this.SetParamArraySimple(map, prefix + "IpWhiteList.", this.IpWhiteList);
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamArrayObj(map, prefix + "Partitions.", this.Partitions);
            this.SetParamSimple(map, prefix + "EnableAclRule", this.EnableAclRule);
            this.SetParamArrayObj(map, prefix + "AclRuleList.", this.AclRuleList);
            this.SetParamObj(map, prefix + "QuotaConfig.", this.QuotaConfig);
            this.SetParamSimple(map, prefix + "ReplicaNum", this.ReplicaNum);
        }
    }
}

