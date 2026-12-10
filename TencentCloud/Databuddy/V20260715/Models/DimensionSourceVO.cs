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

    public class DimensionSourceVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Binding record ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Source type. Valid values: 0 (data table) and 1 (logical view).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceCategory")]
        public long? SourceCategory{ get; set; }

        /// <summary>
        /// Source table information (has a value when SourceCategory=0), including database name/table name/catalog.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public SourceVO Source{ get; set; }

        /// <summary>
        /// Logical view ID (has a value when SourceCategory=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewId")]
        public string LogicalViewId{ get; set; }

        /// <summary>
        /// Logical view name (has a value when SourceCategory=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewName")]
        public string LogicalViewName{ get; set; }

        /// <summary>
        /// Dimension field name under this source (column names can vary across sources).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColName")]
        public string ColName{ get; set; }

        /// <summary>
        /// Field type under this source.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColType")]
        public string ColType{ get; set; }

        /// <summary>
        /// Field description under this source.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColDesc")]
        public string ColDesc{ get; set; }

        /// <summary>
        /// Virtual field expression under this source. If not empty, the field is a virtual field. Multiple sources must be under the same catalog. For the data source/catalog source, see the corresponding fields of the top-level DimensionVO.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Expression")]
        public string Expression{ get; set; }

        /// <summary>
        /// Indicates whether the field is a partition field under this source.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionCol")]
        public bool? PartitionCol{ get; set; }

        /// <summary>
        /// Indicates whether it is the primary binding: the source of values for dictionary values and legacy protocol single-value fields (ColName, Source). Exactly one entry in SourceList is true.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryBinding")]
        public bool? PrimaryBinding{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "SourceCategory", this.SourceCategory);
            this.SetParamObj(map, prefix + "Source.", this.Source);
            this.SetParamSimple(map, prefix + "LogicalViewId", this.LogicalViewId);
            this.SetParamSimple(map, prefix + "LogicalViewName", this.LogicalViewName);
            this.SetParamSimple(map, prefix + "ColName", this.ColName);
            this.SetParamSimple(map, prefix + "ColType", this.ColType);
            this.SetParamSimple(map, prefix + "ColDesc", this.ColDesc);
            this.SetParamSimple(map, prefix + "Expression", this.Expression);
            this.SetParamSimple(map, prefix + "PartitionCol", this.PartitionCol);
            this.SetParamSimple(map, prefix + "PrimaryBinding", this.PrimaryBinding);
        }
    }
}

