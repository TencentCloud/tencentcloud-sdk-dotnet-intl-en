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

    public class Catalog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique id of the data catalog.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>Data catalog name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Data catalog type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Data catalog description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>Status information: Registering: 0, pending test: 1, connected: 2, connection failed: 3, deleting: 4, deleted: 5.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Data catalog attributes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public KVPair[] Properties{ get; set; }

        /// <summary>
        /// <p>Operator.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// <p>Owner information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaOwner")]
        public MetaOwner MetaOwner{ get; set; }

        /// <summary>
        /// <p>Audit information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audit")]
        public Audit Audit{ get; set; }

        /// <summary>
        /// <p>Globally unique asset ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetGuid")]
        public string AssetGuid{ get; set; }

        /// <summary>
        /// <p>Current workspace permission level. The value corresponds to PermissionLevel: 0: no permission, 1: read-only, 2: read/write.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentWorkspacePermissionLevel")]
        public long? CurrentWorkspacePermissionLevel{ get; set; }

        /// <summary>
        /// <p>tccatalog.identifier in tccatalog attributes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identifier")]
        public string Identifier{ get; set; }

        /// <summary>
        /// <p>Permission information of the current user on this entity.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionDetail")]
        public PermissionDetail PermissionDetail{ get; set; }

        /// <summary>
        /// <p>Indicates whether it is an external data catalog (a catalog created based on a data source connection, such as MYSQL, EMR_HIVE, TCHOUSE_D, POSTGRESQL, or DLC). true: external catalog; false: built-in catalog (TABLE/MODEL/VOLUME).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExternal")]
        public bool? IsExternal{ get; set; }

        /// <summary>
        /// <p>List of tag information. Note: This is returned only when FetchTags=true in the request. By default, it is not returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public CommonTagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>Data catalog source.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }

        /// <summary>
        /// <p>Catalog name or database name on the connection side (only available for three-part data sources in the analysis edition; empty string for two-part data sources). For MySQL-kernel three-part data sources such as Doris, StarRocks, and TChouse-D: external catalog name. For PG-kernel three-part data sources such as PostgreSQL, Tencent PG, GaussDB, and Hologres: databaseName. For two-part data sources such as MySQL: empty string. Note: This field is valid only in the analysis edition (CatalogSource=CONNECTION) and is not populated in the professional edition (METALAKE).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionCatalogName")]
        public string ConnectionCatalogName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Properties.", this.Properties);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamObj(map, prefix + "MetaOwner.", this.MetaOwner);
            this.SetParamObj(map, prefix + "Audit.", this.Audit);
            this.SetParamSimple(map, prefix + "AssetGuid", this.AssetGuid);
            this.SetParamSimple(map, prefix + "CurrentWorkspacePermissionLevel", this.CurrentWorkspacePermissionLevel);
            this.SetParamSimple(map, prefix + "Identifier", this.Identifier);
            this.SetParamObj(map, prefix + "PermissionDetail.", this.PermissionDetail);
            this.SetParamSimple(map, prefix + "IsExternal", this.IsExternal);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
            this.SetParamSimple(map, prefix + "ConnectionCatalogName", this.ConnectionCatalogName);
        }
    }
}

