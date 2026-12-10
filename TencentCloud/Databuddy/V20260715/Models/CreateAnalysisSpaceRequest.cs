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

    public class CreateAnalysisSpaceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID, which can be obtained from the current DataBuddy workspace context.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Analysis space name (required; unique within the same workspace of the same enterprise; no more than 256 characters in length)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Analysis space description (optional)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>List of resources to bind at creation, optional and no more than 30 entries. Supported types: TABLE=data table, SEMANTIC_MODEL=metric model, ENTITY=ontology entity, LOGICAL_VIEW=logical view; Pass ResourceType and ResourceId for each entry.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public AnalysisSpaceResourceItem[] Resources{ get; set; }

        /// <summary>
        /// <p>List of sample questions (optional; up to 20 entries, each no more than 500 characters in length)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExampleQuestions")]
        public string[] ExampleQuestions{ get; set; }

        /// <summary>
        /// <p>Analysis space type. Valid values: 1=normal space (default), 2=temporary analysis space (temporary scenarios such as one-time DataBuddy sessions)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceType")]
        public long? SpaceType{ get; set; }

        /// <summary>
        /// <p>TC resource selection compute resource id (if empty, the backend fills in the default value)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceId")]
        public string ComputeResourceId{ get; set; }

        /// <summary>
        /// <p>Compute resource type tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>URL of the homepage image on the embedded page (optional; Wallace embedded UI optimization requirement). Display location: Brand image area in the middle of the embedded page homepage. The frontend uploads the image, obtains the URL, and then passes it to the backend. The backend only persists it and does not validate the image content. Empty string = no homepage image set.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HomepageImage")]
        public string HomepageImage{ get; set; }

        /// <summary>
        /// <p>Welcome message on the embedded page homepage (optional; Wallace embedded UI optimization requirement). Display location: Below the title at the top of the embedded page homepage. Recommended length: no more than 30 characters. Empty string = no welcome message displayed on the homepage.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WelcomeMessage")]
        public string WelcomeMessage{ get; set; }

        /// <summary>
        /// <p>User avatar (only accepts cos allowlist cos.wedata3.hos and random avatar CDN: cloudcache.tencent-cloud.com/qcloud/ui/static/We_Data/*.png)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Avatar")]
        public string Avatar{ get; set; }

        /// <summary>
        /// <p>Whether to prepare data assets in the background (optional, default: false): When true, the request only performs parameter validation, and the agent is set to PREPARING and returned immediately. Resource validation, writing, and knowledge base synchronization are completed in the background. The frontend polls PrepareStatus of GetAnalysisSpace. If not passed, synchronous behavior is maintained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsyncPrepare")]
        public bool? AsyncPrepare{ get; set; }

        /// <summary>
        /// <p>Analysis report preference: TRACEABLE=analysis traceability, PRESENTATION=reporting and sharing. If not passed, the default rule of the current tenant is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportStyle")]
        public string ReportStyle{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "Resources.", this.Resources);
            this.SetParamArraySimple(map, prefix + "ExampleQuestions.", this.ExampleQuestions);
            this.SetParamSimple(map, prefix + "SpaceType", this.SpaceType);
            this.SetParamSimple(map, prefix + "ComputeResourceId", this.ComputeResourceId);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "HomepageImage", this.HomepageImage);
            this.SetParamSimple(map, prefix + "WelcomeMessage", this.WelcomeMessage);
            this.SetParamSimple(map, prefix + "Avatar", this.Avatar);
            this.SetParamSimple(map, prefix + "AsyncPrepare", this.AsyncPrepare);
            this.SetParamSimple(map, prefix + "ReportStyle", this.ReportStyle);
        }
    }
}

