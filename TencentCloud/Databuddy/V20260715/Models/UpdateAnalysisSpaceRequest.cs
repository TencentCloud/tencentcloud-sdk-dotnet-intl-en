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

    public class UpdateAnalysisSpaceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique identifier of the analysis space. You can obtain it from the return value of CreateAnalysisSpace, the list items of ListAnalysisSpaces, or the return value of GetAnalysisSpace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceId")]
        public string AnalysisSpaceId{ get; set; }

        /// <summary>
        /// <p>Workspace ID. You can obtain it from the current DataBuddy workspace context.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>List of sample questions (required, with full overwrite semantics). The caller must return the complete current list; Passing an empty array [] clears it. A maximum of 20 entries is allowed, and each entry cannot exceed 500 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExampleQuestions")]
        public string[] ExampleQuestions{ get; set; }

        /// <summary>
        /// <p>Analysis space name (optional; if passed, it will be updated; cannot exceed 256 characters)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Analysis space description (optional; if passed, it will be updated)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Analysis space compute resource id, which is discarded and not processed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceId")]
        public string ComputeResourceId{ get; set; }

        /// <summary>
        /// <p>Compute resource type label (SPARK/DORIS), which is discarded and not processed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>URL of the embedded page home image (optional; Wallace embedded UI optimization requirement). proto3 optional PATCH tri-state: Not passed → no modification (keep the original value); Explicitly pass an empty string → clear the home image (return to the unuploaded state); Explicitly pass a non-empty value → update the home image URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HomepageImage")]
        public string HomepageImage{ get; set; }

        /// <summary>
        /// <p>Welcome message on the embedded page home (optional; Wallace embedded UI optimization requirement). proto3 optional PATCH tri-state (semantics are the same as HomepageImage); Recommended to be no more than 30 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WelcomeMessage")]
        public string WelcomeMessage{ get; set; }

        /// <summary>
        /// <p>Whether to display sql (0: do not display, 1: display). Default value: 1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowSql")]
        public long? ShowSql{ get; set; }

        /// <summary>
        /// <p>User avatar (only accepts cos allowlist cos.wedata3.hos and random avatar CDN: cloudcache.tencent-cloud.com/qcloud/ui/static/We_Data/*.png)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Avatar")]
        public string Avatar{ get; set; }

        /// <summary>
        /// <p>Analysis report preference (optional): TRACEABLE=analysis traceability, PRESENTATION=reporting and sharing; If not passed, no modification is made.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportStyle")]
        public string ReportStyle{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AnalysisSpaceId", this.AnalysisSpaceId);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamArraySimple(map, prefix + "ExampleQuestions.", this.ExampleQuestions);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ComputeResourceId", this.ComputeResourceId);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "HomepageImage", this.HomepageImage);
            this.SetParamSimple(map, prefix + "WelcomeMessage", this.WelcomeMessage);
            this.SetParamSimple(map, prefix + "ShowSql", this.ShowSql);
            this.SetParamSimple(map, prefix + "Avatar", this.Avatar);
            this.SetParamSimple(map, prefix + "ReportStyle", this.ReportStyle);
        }
    }
}

