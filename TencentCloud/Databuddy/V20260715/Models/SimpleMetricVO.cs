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

    public class SimpleMetricVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Metric ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Metric Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Metric label.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// Metric business caliber.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Metric technical caliber.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalculateDescription")]
        public string CalculateDescription{ get; set; }

        /// <summary>
        /// Metric remarks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Note")]
        public string Note{ get; set; }

        /// <summary>
        /// Metric level: 0-Undefined 1-T1 2-T2 3-T3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricLevel")]
        public long? MetricLevel{ get; set; }

        /// <summary>
        /// Metric type: 0-Simple metric 1-Derived metric 2-Conversion metric 3-Ratio metric 4-Cumulative metric, etc.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Technical owner ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevelopOwnerId")]
        public string DevelopOwnerId{ get; set; }

        /// <summary>
        /// Technical owner name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevelopOwnerName")]
        public string DevelopOwnerName{ get; set; }

        /// <summary>
        /// Business owner ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessOwnerId")]
        public string BusinessOwnerId{ get; set; }

        /// <summary>
        /// Business owner name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessOwnerName")]
        public string BusinessOwnerName{ get; set; }

        /// <summary>
        /// Metadata status: 3-Draft 1-Published 2-Offline
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataStatus")]
        public long? MetadataStatus{ get; set; }

        /// <summary>
        /// Metric initial index.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public string Index{ get; set; }

        /// <summary>
        /// Offset window.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffsetWindow")]
        public OffsetWindowVO OffsetWindow{ get; set; }

        /// <summary>
        /// Metric filter conditions.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public string Filter{ get; set; }

        /// <summary>
        /// Source ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// List of source IDs of dependent metrics.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedSourceIdList")]
        public string[] RelatedSourceIdList{ get; set; }

        /// <summary>
        /// <p>Logical view ID (either this or SourceId is required; it has a value when SourceCategory=1)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewId")]
        public string LogicalViewId{ get; set; }

        /// <summary>
        /// <p>Source type: 0-Data source table 1-Logical view</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceCategory")]
        public long? SourceCategory{ get; set; }

        /// <summary>
        /// <p>List of LogicalViewIds of dependent simple metrics (only derived metrics have values; this is complementary to RelatedSourceIdList: a derived metric can depend on both data table metrics and logical view metrics, so the frontend needs to read both lists to obtain the complete set of dependency sources)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedLogicalViewIdList")]
        public string[] RelatedLogicalViewIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CalculateDescription", this.CalculateDescription);
            this.SetParamSimple(map, prefix + "Note", this.Note);
            this.SetParamSimple(map, prefix + "MetricLevel", this.MetricLevel);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "DevelopOwnerId", this.DevelopOwnerId);
            this.SetParamSimple(map, prefix + "DevelopOwnerName", this.DevelopOwnerName);
            this.SetParamSimple(map, prefix + "BusinessOwnerId", this.BusinessOwnerId);
            this.SetParamSimple(map, prefix + "BusinessOwnerName", this.BusinessOwnerName);
            this.SetParamSimple(map, prefix + "MetadataStatus", this.MetadataStatus);
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamObj(map, prefix + "OffsetWindow.", this.OffsetWindow);
            this.SetParamSimple(map, prefix + "Filter", this.Filter);
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamArraySimple(map, prefix + "RelatedSourceIdList.", this.RelatedSourceIdList);
            this.SetParamSimple(map, prefix + "LogicalViewId", this.LogicalViewId);
            this.SetParamSimple(map, prefix + "SourceCategory", this.SourceCategory);
            this.SetParamArraySimple(map, prefix + "RelatedLogicalViewIdList.", this.RelatedLogicalViewIdList);
        }
    }
}

