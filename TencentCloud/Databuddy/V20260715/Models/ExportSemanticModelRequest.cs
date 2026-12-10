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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ExportSemanticModelRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Semantic model ID, which can be obtained through the ListSemanticModels API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemanticModelId")]
        public string SemanticModelId{ get; set; }

        /// <summary>
        /// <p>Metric ID, which can be obtained through the ListMetrics API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricId")]
        public string MetricId{ get; set; }

        /// <summary>
        /// <p>Dimension ID, which can be obtained through the ListDimensions API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DimensionId")]
        public string DimensionId{ get; set; }

        /// <summary>
        /// <p>Semantic model name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemanticModelName")]
        public string SemanticModelName{ get; set; }

        /// <summary>
        /// <p>Metric name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// <p>Dimension name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DimensionName")]
        public string DimensionName{ get; set; }

        /// <summary>
        /// <p>Entity ID, which can be obtained through the ListEntities API of the wedata cloud API. Alternatively, you can pass EntityName (the English name of the entity).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityId")]
        public string EntityId{ get; set; }

        /// <summary>
        /// <p>Entity name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityName")]
        public string EntityName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "SemanticModelId", this.SemanticModelId);
            this.SetParamSimple(map, prefix + "MetricId", this.MetricId);
            this.SetParamSimple(map, prefix + "DimensionId", this.DimensionId);
            this.SetParamSimple(map, prefix + "SemanticModelName", this.SemanticModelName);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "DimensionName", this.DimensionName);
            this.SetParamSimple(map, prefix + "EntityId", this.EntityId);
            this.SetParamSimple(map, prefix + "EntityName", this.EntityName);
        }
    }
}

