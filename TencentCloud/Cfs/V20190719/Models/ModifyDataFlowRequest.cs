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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class ModifyDataFlowRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Data flow management ID, obtained through the data flow query API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFlowId")]
        public string DataFlowId{ get; set; }

        /// <summary>
        /// File system ID, which can be obtained through [DescribeCfsFileSystems](https://www.tencentcloud.com/document/product/582/38170?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// Data flow name. It supports up to 64 characters and can include Chinese characters, digits, underscores (_), and hyphens (-).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFlowName")]
        public string DataFlowName{ get; set; }

        /// <summary>
        /// Secret ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretId")]
        public string SecretId{ get; set; }

        /// <summary>
        /// Secret key.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKey")]
        public string SecretKey{ get; set; }

        /// <summary>
        /// Topic Parameter used by KafkaConsumer during consumption
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserKafkaTopic")]
        public string UserKafkaTopic{ get; set; }

        /// <summary>
        /// Service address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerAddr")]
        public string ServerAddr{ get; set; }

        /// <summary>
        /// name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// Kafka consumer password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// Metadata incremental update switch. 1: Enable; 0: Disable.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRefresh")]
        public ulong? AutoRefresh{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataFlowId", this.DataFlowId);
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "DataFlowName", this.DataFlowName);
            this.SetParamSimple(map, prefix + "SecretId", this.SecretId);
            this.SetParamSimple(map, prefix + "SecretKey", this.SecretKey);
            this.SetParamSimple(map, prefix + "UserKafkaTopic", this.UserKafkaTopic);
            this.SetParamSimple(map, prefix + "ServerAddr", this.ServerAddr);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamSimple(map, prefix + "AutoRefresh", this.AutoRefresh);
        }
    }
}

