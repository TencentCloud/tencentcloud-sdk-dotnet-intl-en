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

    public class GetAnalysisSpaceRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique identifier of the analysis space. It is returned after the analysis space is created by calling CreateAnalysisSpace. It can also be obtained from the list items returned by ListAnalysisSpaces or from the return value of GetAnalysisSpace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceId")]
        public string AnalysisSpaceId{ get; set; }

        /// <summary>
        /// <p>Analysis space name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Description of the analysis space (may be an empty string).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>UIN of the creator.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserUin")]
        public string CreateUserUin{ get; set; }

        /// <summary>
        /// <p>Creation time, a millisecond Unix timestamp (for example, 1784616382163).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>UIN of the user who last modified the analysis space.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserUin")]
        public string UpdateUserUin{ get; set; }

        /// <summary>
        /// <p>Last modification time, a millisecond Unix timestamp (for example, 1784616382163).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>List of sample questions (an empty array [] if there are no sample questions).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExampleQuestions")]
        public string[] ExampleQuestions{ get; set; }

        /// <summary>
        /// <p>Permission information of the current user on the analysis space (for UI display only, not for authentication). If the permission service is abnormal, this value is null, and the frontend should fall back to the minimum permission.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionInfo")]
        public AnalysisSpacePermissionInfo PermissionInfo{ get; set; }

        /// <summary>
        /// <p>ID of the bound private knowledge base (this field is always non-empty as long as the analysis space exists).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbId")]
        public string KbId{ get; set; }

        /// <summary>
        /// <p>Analysis space type. Valid values: 1=standard space (default); 2=temporary analysis space (for temporary scenarios such as one-time DataBuddy sessions).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceType")]
        public long? SpaceType{ get; set; }

        /// <summary>
        /// <p>Computing resource ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceId")]
        public string ComputeResourceId{ get; set; }

        /// <summary>
        /// <p>Type of the computing resource id (SPARK/DORIS).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>URL of the homepage image on the embedded page (for the Wallace embedded UI optimization). An empty string indicates that it is not set. This value is read directly from the database and displayed in the brand image area in the middle of the embedded page homepage.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HomepageImage")]
        public string HomepageImage{ get; set; }

        /// <summary>
        /// <p>Welcome message on the embedded page homepage (for the Wallace embedded UI optimization). An empty string indicates that it is not set (not displayed on the homepage). This value is read directly from the database and displayed below the title at the top of the embedded page homepage. A maximum of 30 characters is recommended.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WelcomeMessage")]
        public string WelcomeMessage{ get; set; }

        /// <summary>
        /// <p>Whether to display sql (1-display, 0-do not display). Default value: 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowSql")]
        public long? ShowSql{ get; set; }

        /// <summary>
        /// <p>Owner name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerName")]
        public string OwnerName{ get; set; }

        /// <summary>
        /// <p>User avatar.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Avatar")]
        public string Avatar{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AnalysisSpaceId", this.AnalysisSpaceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreateUserUin", this.CreateUserUin);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateUserUin", this.UpdateUserUin);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamArraySimple(map, prefix + "ExampleQuestions.", this.ExampleQuestions);
            this.SetParamObj(map, prefix + "PermissionInfo.", this.PermissionInfo);
            this.SetParamSimple(map, prefix + "KbId", this.KbId);
            this.SetParamSimple(map, prefix + "SpaceType", this.SpaceType);
            this.SetParamSimple(map, prefix + "ComputeResourceId", this.ComputeResourceId);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "HomepageImage", this.HomepageImage);
            this.SetParamSimple(map, prefix + "WelcomeMessage", this.WelcomeMessage);
            this.SetParamSimple(map, prefix + "ShowSql", this.ShowSql);
            this.SetParamSimple(map, prefix + "OwnerName", this.OwnerName);
            this.SetParamSimple(map, prefix + "Avatar", this.Avatar);
        }
    }
}

