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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class ApmSampleConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceKey")]
        public string InstanceKey{ get; set; }

        /// <summary>
        /// Service name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// Sampling name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleName")]
        public string SampleName{ get; set; }

        /// <summary>
        /// API name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationName")]
        public string OperationName{ get; set; }

        /// <summary>
        /// Number of spans sampled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpanNum")]
        public long? SpanNum{ get; set; }

        /// <summary>
        /// Sampling configuration switch. 0: Off; 1: On
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Tag array
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public APMKVItem[] Tags{ get; set; }

        /// <summary>
        /// Sampling rate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleRate")]
        public long? SampleRate{ get; set; }

        /// <summary>
        /// Specifies the matching method. 0: exact match (default); 1: prefix match; 2: suffix match.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationType")]
        public long? OperationType{ get; set; }

        /// <summary>
        /// Configuration ID.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceKey", this.InstanceKey);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "SampleName", this.SampleName);
            this.SetParamSimple(map, prefix + "OperationName", this.OperationName);
            this.SetParamSimple(map, prefix + "SpanNum", this.SpanNum);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "SampleRate", this.SampleRate);
            this.SetParamSimple(map, prefix + "OperationType", this.OperationType);
            this.SetParamSimple(map, prefix + "Id", this.Id);
        }
    }
}

