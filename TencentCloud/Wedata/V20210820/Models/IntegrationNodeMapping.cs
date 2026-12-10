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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class IntegrationNodeMapping : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Source Node ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// Target Node ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SinkId")]
        public string SinkId{ get; set; }

        /// <summary>
        /// Source Node Schema
        /// Note: This field may return null, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceSchema")]
        public IntegrationNodeSchema[] SourceSchema{ get; set; }

        /// <summary>
        /// Node Schema Mapping
        /// Note: This field may return null, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaMappings")]
        public IntegrationNodeSchemaMapping[] SchemaMappings{ get; set; }

        /// <summary>
        /// Node Mapping Extended Information
        /// Note: This field may return null, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtConfig")]
        public RecordField[] ExtConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamSimple(map, prefix + "SinkId", this.SinkId);
            this.SetParamArrayObj(map, prefix + "SourceSchema.", this.SourceSchema);
            this.SetParamArrayObj(map, prefix + "SchemaMappings.", this.SchemaMappings);
            this.SetParamArrayObj(map, prefix + "ExtConfig.", this.ExtConfig);
        }
    }
}

