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

    public class UpdateWorkspaceUsersTagsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Required. List of user UINs. A maximum of 100 UINs can be specified at a time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserUins")]
        public string[] UserUins{ get; set; }

        /// <summary>
        /// <p>Required. Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Set of tags to update (tag dimensions and tag values are specified by ID). Overwrite semantics: After being passed in, it overwrites all directly bound tags of the target user. If not passed in or an empty array is passed in, all directly bound tags of the target user are cleared. In each element, TagId is required, and Values[].TagValueId is required. The passed-in TagValue, Source, and GroupNames are not read by the server and do not need to be passed in. Tag dimensions and tag values can be created through CreateTags / CreateTagValues first, and then their IDs can be obtained through ListTags (TagId is from Items[].TagId, and TagValueId is from Items[].TagValues[].TagValueId).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public UserTagInfo[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "UserUins.", this.UserUins);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

